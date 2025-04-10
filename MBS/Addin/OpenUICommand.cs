using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using System.Reflection;
using MBS.ui;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MBS
{
    /// <summary>
    /// Command code to be executed when button is clicked.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class OpenUICommand : IExternalCommand
    {
        /// <summary>
        /// Execute when the button is clicked. 
        /// Pop up the UI from Mainform.cs
        /// </summary>
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIApplication uiApp = commandData.Application; 
            Document doc = uiApp.ActiveUIDocument.Document;
            APIMethod apiMethod = new APIMethod();
            ProjectInfo projectInfo = doc.ProjectInformation;

            // Create a new ProjectInfoModel instance
            string creationGuid = doc.CreationGUID.ToString();
            ProjectInfoModel projectInfoModel = new ProjectInfoModel();
            bool hasFetchedData = false;

            #region Might use later
            projectInfoModel.CreationGUID = creationGuid;
            //projectInfoModel.ProjectStatus = projectInfo.get_Parameter(BuiltInParameter.PROJECT_STATUS).AsString();
            projectInfoModel.ProjectID = projectInfo.get_Parameter(BuiltInParameter.PROJECT_NUMBER).AsString();
            projectInfoModel.ProjectName = projectInfo.get_Parameter(BuiltInParameter.PROJECT_NAME).AsString();
            projectInfoModel.LocationID = projectInfo.get_Parameter(BuiltInParameter.PROJECT_ADDRESS).AsString();
            projectInfoModel.ProjectStartDate = projectInfo.get_Parameter(BuiltInParameter.PROJECT_ISSUE_DATE).AsString();
            #endregion

            try
            {
                // ✅ Attempt to fetch project data from the API
                var fetchedData = Task.Run(() => apiMethod.GetProjectDataAsync(creationGuid)).Result;

                if (fetchedData != null)
                {
                    projectInfoModel = fetchedData; // Assign fetched data to projectInfoModel
                    hasFetchedData = true; // Set the flag to true if data is fetched
                }
                else
                {
                    projectInfoModel.ProjectStatus = "NOT_EXISTED";
                    MessageBox.Show("Project's CreationGUID has not existed in the database.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (AggregateException ex) when (ex.InnerException is HttpRequestException)
            {
                MessageBox.Show($"Failed to connect to the API. Please check your network or API service.\n\nError: {ex.InnerException.Message}",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // 🔁 Repeat PullStatusForm if user needs to fix input for a failed POST
            bool formConfirmed = false;

            while (!formConfirmed)
            {
                using (PullStatusForm form = new PullStatusForm(creationGuid, projectInfoModel, !hasFetchedData))
                {
                    if (form.ShowDialog() != DialogResult.OK)
                    {
                        return Result.Cancelled; // ❌ User canceled the dialog
                    }

                    

                    // ⛏ If project did not exist, try to POST it
                    if (!hasFetchedData)
                    {
                        try
                        {
                            var postResult = Task.Run(() => apiMethod.CreateNewProjectAsync(projectInfoModel)).Result;

                            if (!postResult)
                            {
                                MessageBox.Show("❗ Failed to create new project record.\nPlease check the values and try again.",
                                    "API Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                continue; // 🔁 Show form again
                            }

                            hasFetchedData = true; // ✅ Successfully created
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"❗ Error during API call: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            continue; // 🔁 Show form again
                        }
                    }

                    formConfirmed = true; // ✅ Exit loop after success or if project already existed
                }
            }

            // Update projectInfoModel with the values from the form
            try
            {
                using (Transaction trans = new Transaction(doc, "Set Project Info"))
                {
                    trans.Start();

                    projectInfo.get_Parameter(BuiltInParameter.PROJECT_STATUS).Set(projectInfoModel.ProjectStatus);
                    projectInfo.get_Parameter(BuiltInParameter.PROJECT_NUMBER).Set(projectInfoModel.ProjectID);
                    projectInfo.get_Parameter(BuiltInParameter.PROJECT_NAME).Set(projectInfoModel.ProjectName);
                    projectInfo.get_Parameter(BuiltInParameter.PROJECT_ADDRESS).Set(projectInfoModel.LocationID);
                    projectInfo.get_Parameter(BuiltInParameter.PROJECT_ISSUE_DATE).Set(projectInfoModel.ProjectStartDate);
                    trans.Commit();
                }
                TaskDialog.Show("Success", "Project information parameters updated successfully!");
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"An error occurred: {ex.Message}");
                return Result.Failed;
            }
            #region Open the Mainform dialog
            using (System.Windows.Forms.Form form = new Mainform(commandData, projectInfoModel))
            {
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    return Result.Succeeded;
                }
                else
                {
                    return Result.Failed;
                }
            }
            #endregion
        }
    }
}
