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

            // Create a new ProjectInfoModel instance
            ProjectInfoModel projectInfoModel = new ProjectInfoModel();

            // Get the current project information
            ProjectInfo projectInfo = doc.ProjectInformation;
            projectInfoModel.CreationGUID = doc.CreationGUID.ToString();
            projectInfoModel.ProjectStatus = projectInfo.get_Parameter(BuiltInParameter.PROJECT_STATUS).AsString();
            projectInfoModel.ProjectNumber = projectInfo.get_Parameter(BuiltInParameter.PROJECT_NUMBER).AsString();
            projectInfoModel.ProjectName = projectInfo.get_Parameter(BuiltInParameter.PROJECT_NAME).AsString();
            projectInfoModel.ProjectAddress = projectInfo.get_Parameter(BuiltInParameter.PROJECT_ADDRESS).AsString();
            projectInfoModel.ProjectStartDate = projectInfo.get_Parameter(BuiltInParameter.PROJECT_ISSUE_DATE).AsString();


            #region old approach
            // Fetch module types from the database
            projectInfoModel.ModuleTypes = Task.Run(() => apiMethod.GetModuleTypesAsync()).Result;

            // Check if CreationGUID exists in DB
            bool projectExists = Task.Run(() => apiMethod.ProjectExistsAsync(projectInfoModel.CreationGUID)).Result;

            if (projectExists) // IF EXISTS
            {
                // Fetch project data from the database
                projectInfoModel = Task.Run(() => apiMethod.GetProjectDataAsync(projectInfoModel.CreationGUID)).Result;

                // Show Input dialog with text boxes disabled
                using (PullStatusForm form = new PullStatusForm(projectInfoModel, false))
                {
                    if (form.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                    {
                        return Result.Cancelled;
                    }
                }
            }
            else // IF NOT EXISTS
            {
                // Show Input dialog with text boxes enabled
                using (PullStatusForm form = new PullStatusForm(projectInfoModel, true))
                {
                    if (form.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                    {
                        return Result.Cancelled;
                    }

                    // Set the project parameter
                    try
                    {
                        using (Transaction trans = new Transaction(doc, "Set Project Info"))
                        {
                            trans.Start();

                            projectInfo.get_Parameter(BuiltInParameter.PROJECT_STATUS).Set(projectInfoModel.ProjectStatus);
                            projectInfo.get_Parameter(BuiltInParameter.PROJECT_NUMBER).Set(projectInfoModel.ProjectNumber);
                            projectInfo.get_Parameter(BuiltInParameter.PROJECT_NAME).Set(projectInfoModel.ProjectName);
                            projectInfo.get_Parameter(BuiltInParameter.PROJECT_ADDRESS).Set(projectInfoModel.ProjectAddress);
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
                }
            }
            #endregion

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
