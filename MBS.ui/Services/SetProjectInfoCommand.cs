using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace MBS.ui
{
    [Transaction(TransactionMode.Manual)]
    public class SetProjectInfoCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;


            try
            {
                using (Transaction trans = new Transaction(doc, "Set Project Info"))
                {
                    trans.Start();

                    ProjectInfo projectInfo = doc.ProjectInformation;
                    Parameter param = projectInfo.get_Parameter(BuiltInParameter.PROJECT_NAME);

                    if (param != null && param.StorageType == StorageType.String)
                    {
                        param.Set("calling external command"); // Replace with your desired name
                    }

                    trans.Commit();
                    TaskDialog.Show("Success", "Project name updated successfully!");
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"An error occurred: {ex.Message}");
                return Result.Failed;
            }

            return Result.Succeeded;
        }
    }
}
