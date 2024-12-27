using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using System.Reflection;
using System.Windows.Media.Imaging;
using System;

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
                RibbonPanel ribbonPanel = application.CreateRibbonPanel("MBS");

                // Create a push button in the ribbon panel "MBS", to trigger a command "OpenUICommand"
                string thisAssemblyPath = Assembly.GetExecutingAssembly().Location;

                // Create button data
                PushButtonData buttonData = new PushButtonData(
                "MBS",
                "Open UI",
                thisAssemblyPath,
                "MBS.OpenUICommand");

                // Create push button based on button data
                PushButton pushButton = (PushButton)ribbonPanel.AddItem(buttonData);
                //if (pushButton == null)
                //{
                //    throw new InvalidOperationException("Failed to create the push button.");
                //}

                // Add logo to the button
                Uri uriImage = new Uri(@"D:\LYDANGHUY\HYU\02 RESEARCH\202410-J-MP_BIM\01-REVIT ADD-IN\MBS-RevitAddin\MBS\Images\MBS-Logo-32x32.png");
               
                pushButton.LargeImage = new BitmapImage(uriImage);                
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