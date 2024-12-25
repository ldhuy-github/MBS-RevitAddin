namespace MBS.core
{
    using Autodesk.Revit.DB;
    using Autodesk.Revit.UI;
    /// <summary>
    /// Command code to be executed when button is clicked.
    /// </summary>
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    [Autodesk.Revit.Attributes.Regeneration(Autodesk.Revit.Attributes.RegenerationOption.Manual)]
    public class OpenUICommand : IExternalCommand
    {
        #region public methods
        /// <summary>
        /// Pop up the UI from Mainform.cs
        /// </summary>
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                // Create an instance of the Mainform
                Mainform mainForm = new Mainform();

                // Get the Revit main window handle
                IntPtr revitWindowHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

                // Create a new WindowInteropHelper and set the owner to the Revit main window
                WindowInteropHelper helper = new WindowInteropHelper(mainForm);
                helper.Owner = revitWindowHandle;

                // Show the form as a dialog
                mainForm.ShowDialog();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }

        #endregion
    }
}
