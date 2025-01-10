using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace MBS.ui
{
    public static class RevitDocumentHelper
    {
        public static void SetProjectNameParameter(Document doc, string value)
        {
            using (Transaction trans = new Transaction(doc, "Set Project Name"))
            {
                trans.Start();

                ProjectInfo projectInfo = doc.ProjectInformation;
                if (projectInfo != null)
                {
                    projectInfo.Name = value;
                }

                trans.Commit();
            }
        }

        public static void ExecuteExternalCommand(ExternalCommandData commandData, string commandName)
        {
            try
            {
                var commandType = Type.GetType(commandName);
                if (commandType == null)
                {
                    TaskDialog.Show("Error", $"Command {commandName} not found.");
                    return;
                }

                var command = Activator.CreateInstance(commandType) as IExternalCommand;
                if (command != null)
                {
                    string message = string.Empty;
                    ElementSet elements = new ElementSet();
                    command.Execute(commandData, ref message, elements);
                }
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"An error occurred: {ex.Message}");
            }
        }
    }
}
