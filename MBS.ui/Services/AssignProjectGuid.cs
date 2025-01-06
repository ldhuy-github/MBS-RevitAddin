//using System;
//using Autodesk.Revit.UI;
//using Autodesk.Revit.DB;


//namespace MBS.ui
//{
//    public class AssignProjectGuid 
//    {
//        public static void AssignProjectGUID(ExternalCommandData commandData)
//        {
//            // Generate a new GUID 
//            string newGuid = Guid.NewGuid().ToString();

//            // Get the current document
//            Document doc = commandData.Application.ActiveUIDocument.Document;

//            if (doc == null)
//            {
//                Autodesk.Revit.UI.TaskDialog.Show("Error", "No active document found.");
//                return;
//            }

//            // Start a transaction 
//            using (Transaction trans = new Transaction(doc, "Assign Project GUID"))
//            {
//                trans.Start();

//                // Get the Project Information element
//                ProjectInfo projectInfo = doc.ProjectInformation;

//                // Get the "Project GUID" parameter
//                Parameter projectGuidParam = projectInfo.LookupParameter("Project GUID");

//                if (projectGuidParam != null)
//                {
//                    // Set the parameter value to the new GUID
//                    projectGuidParam.Set(newGuid);
//                }
//                else
//                {
//                    Autodesk.Revit.UI.TaskDialog.Show("Error", "The 'Project GUID' parameter was not found. Please create one.");
//                }

//                // Commit the transaction
//                trans.Commit();
//            }
//        }
//    }
//}
