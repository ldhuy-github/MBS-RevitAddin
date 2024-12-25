using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Reflection;
using System.Windows.Media.Imaging; 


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
                // Create a push button in the ribbon panel "MBS"
                string thisAssemblyPath = Assembly.GetExecutingAssembly().Location;
                PushButtonData buttonData = new PushButtonData(
                "MBS",
                "Open UI",
                thisAssemblyPath,
                "MBS.ShowUICommand");

                PushButton? pushButton = ribbonPanel.AddItem(buttonData) as PushButton;
                if (pushButton == null)
                {
                    throw new InvalidOperationException("Failed to create the push button.");
                }

                // Add logo to the button
                Uri uriImage = new Uri(@"D:\LYDANGHUY\HYU\02 RESEARCH\202410-J-MP_BIM\01-REVIT ADD-IN\MBS-demo\MBS\MBS-Logo-32x32.png");
                BitmapImage largeImage = new BitmapImage(uriImage);
                pushButton.LargeImage = largeImage;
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

        public async Task GetAvailableModules()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync("http://localhost:8000/bim/available-modules");
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine(responseBody);
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine("\nException Caught!");
                    Console.WriteLine("Message :{0} ", e.Message);
                }
            }
        }
      
    }
}