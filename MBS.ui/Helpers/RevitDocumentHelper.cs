using Autodesk.Revit.DB;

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
    }
}
