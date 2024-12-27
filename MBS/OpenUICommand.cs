using System.Windows.Forms;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MBS_Add_in;   

namespace MBS
{
    
    /// <summary>
    /// Command code to be executed when button is clicked.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class OpenUICommand : IExternalCommand
    {
        #region public methods
        /// <summary>
        /// Pop up the UI from Mainform.cs
        /// </summary>
        public Result Execute(
            ExternalCommandData commandData, 
            ref string message, 
            ElementSet elements)
        {
            // Your command logic here
            //TaskDialog.Show("Open UI Command", "This is the Open UI Command.");
            //return Result.Succeeded;

            UIApplication uiapp = commandData.Application;
            Document doc = uiapp.ActiveUIDocument.Document;    

            using(System.Windows.Forms.Form form = new Mainform())
            {
                if(form.ShowDialog() == DialogResult.OK)
                {
                    return Result.Succeeded;
                }
                else
                {
                    return Result.Cancelled;
                }
            }
        }
        #endregion
    }
}
