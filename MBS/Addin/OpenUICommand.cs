using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Reflection;
using MBS.ui;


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

            //using(System.Windows.Forms.Form form = new Mainform(doc))
            using (System.Windows.Forms.Form form = new Mainform(commandData))
            {
                if(form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    return Result.Succeeded;
                }
                else
                {
                    return Result.Failed;
                }
            }

            #region Dynamically load the MBS.ui assembly -> Not used
            //try
            //{
            //    // Dynamically load the MBS.ui assembly
            //    Assembly uiAssembly = Assembly.Load("MBS.ui");
            //    if (uiAssembly == null)
            //    {
            //        message = "Failed to load MBS.ui assembly.";
            //        return Result.Failed;
            //    }
            // b5e8ca9c - 6b95 - 44a1 - aae5 - a13d41c900f6
            //    // Get the UIService type
            //    Type uiServiceType = uiAssembly.GetType("MBS.ui.UIService");
            //    if (uiServiceType == null)
            //    {
            //        message = "Failed to find UIService class in MBS.ui.";
            //        return Result.Failed;
            //    }

            //    // Ensure UIService implements IUIService
            //    if (Activator.CreateInstance(uiServiceType) is IUIService uiService)
            //    {
            //        // Show the UI
            //        uiService.ShowUI();
            //        return Result.Succeeded;
            //    }
            //    else
            //    {
            //        message = "UIService does not implement IUIService.";
            //        return Result.Failed;
            //    }
            //}
            //catch (System.Exception ex)
            //{
            //    message = ex.Message;                
            //}

            //return Result.Failed;
            #endregion
        }
    }
}
