using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using System.Reflection;

namespace MBS
{
    /// <remarks>
    /// This application's main class. The class must be Public. 
    /// </remarks>
    [Transaction(TransactionMode.Manual)]
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                // Create a new ribbon panel
                RibbonPanel ribbonPanel = application.CreateRibbonPanel("Module Passport System");

                // Create button data
                PushButtonData buttonData = new PushButtonData(
                    "MPS",
                    "Open",
                    Assembly.GetExecutingAssembly().Location,
                    "MBS.OpenUICommand");


                // Create push button based on button data       
                PushButton pushButton = (PushButton)ribbonPanel.AddItem(buttonData);


                // Set logo image for the button                
                pushButton.LargeImage = ResourceImage.GetImageSource("MBS-Logo-32x32.png");                
            }
            catch (Exception e)
            {
                TaskDialog.Show("Error", e.Message);
            }

            return Result.Succeeded;
        }
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}