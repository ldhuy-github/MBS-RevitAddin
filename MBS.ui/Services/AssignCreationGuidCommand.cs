using System;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using Transaction = Autodesk.Revit.DB.Transaction;

namespace MBS.ui
{
    /// <summary>
    /// This command is temporarily abandonned.
    /// </summary>
    //[Transaction(TransactionMode.Manual)]
    //[Regeneration(RegenerationOption.Manual)]
    public class AssignCreationGuidCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                // Get the current document
                Document doc = commandData.Application.ActiveUIDocument.Document;

                // Define the parameter name
                string paramName = "Project GUID";

                // Access the ProjectInformation element (where project parameters are stored)
                ProjectInfo projectInfo = doc.ProjectInformation;
                if (projectInfo == null)
                {
                    TaskDialog.Show("Error", "Project Information is not available.");
                    return Result.Failed;
                }

                // Retrieve the parameter using the parameter name
                Parameter parameter = projectInfo.LookupParameter(paramName);
                if (parameter == null)
                {
                    TaskDialog.Show("Error", $"The parameter '{paramName}' does not exist in Project Information.");
                    return Result.Failed;
                }

                // Debugging information
                TaskDialog.Show("Debug", $"Parameter '{paramName}' found. StorageType: {parameter.StorageType}, IsReadOnly: {parameter.IsReadOnly}, Id: {parameter.Id}, CreationGUID: {doc.CreationGUID}");

                //// Set the value to "12" within a transaction
                //using (Transaction trans = new Transaction(doc, "Set Project GUID Value"))
                //{
                //    trans.Start();
                //    if (parameter.StorageType == StorageType.String && !parameter.IsReadOnly)
                //    {
                //        // Set the value to the parameter
                //        parameter.Set("12");
                //        TaskDialog.Show("Success", $"The parameter '{paramName}' has been set to: 12");
                //    }
                //    else
                //    {
                //        TaskDialog.Show("Error", $"The parameter '{paramName}' is either read-only or not a string type.");
                //        trans.RollBack();
                //        return Result.Failed;
                //    }

                //    trans.Commit();
                //}
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}