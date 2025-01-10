using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.Attributes;
using Newtonsoft.Json.Linq;
using System.Windows.Forms;

namespace MBS.ui
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand // modify the Command to be callable from the Dialog
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            return SetProjectNameLogic(commandData.Application);
        }

        public static Result SetProjectNameLogic(UIApplication uiApp)
        {
            Document doc = uiApp.ActiveUIDocument.Document;


            using (Transaction trans = new Transaction(doc, "Set Project Name"))
            {
                try
                {
                    trans.Start();

                    ProjectInfo projectInfo = doc.ProjectInformation;
                    if (projectInfo != null)
                    {
                        projectInfo.Name = "value";
                    }

                    trans.Commit();

                    return Result.Succeeded;
                }
                catch (System.Exception ex)
                {
                    trans.RollBack();
                    Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
                    return Result.Failed;
                }
            }
        }
    }
}
