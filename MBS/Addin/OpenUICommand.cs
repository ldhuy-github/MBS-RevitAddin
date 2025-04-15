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
            projectInfoModel.CreationGUID = doc.CreationGUID.ToString();
            //TaskDialog.Show("Success", string.Format("Project GUID: {0}", projectInfoModel.CreationGUID));

            using (ProjectInformationForm form = new ProjectInformationForm(projectInfoModel))
            {
                if (form.ShowDialog() != DialogResult.OK)
                {
                    return Result.Cancelled;
                }
                projectInfoModel = form.ProjectInfo;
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
                    //projectInfo.get_Parameter(BuiltInParameter.PROJECT_ISSUE_DATE).Set(projectInfoModel.ProjectStartDate);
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
