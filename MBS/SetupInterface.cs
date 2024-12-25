namespace MBS
{
    using Autodesk.Revit.UI;
    using ui;
    using res;
    using core;
    /// <summary>
    /// Setup whole addin UI with tabs, panels, buttons, etc.
    /// </summary>
    public class SetupInterface
    {
        #region constructor
        /// <summary>
        /// Default constructor.
        /// Initializes a new instance of the <see cref="SetupInterface"/> class.
        /// </summary>
        public SetupInterface()
        {
        }
        #endregion

        #region public methods
        /// <summary>
        /// Initialize all UI elements on custom created Revit tab.
        /// </summary>
        /// <param name="app">The application.</param>
        public void Initialize(UIControlledApplication app)
        {             
            // Create a ribbon tab.
            string tabName = "MBS";
            app.CreateRibbonTab(tabName);
            
            // Create a panel on the tab.
            var annotateCommandPanel = app.CreateRibbonPanel(tabName, "Open UI");

            // Create a button on the panel.
            //var OpenUI = new RevitPushButtonDataModel 
            //{
            //    Label = "Open MBS's UI", 
            //    Panel = annotateCommandPanel,
            //    CommandNamespacePath = OpenUI.GetPath(), 
            //    Tooltip = "Cool description!!!", // replace it later
            //    IconImageName = "MBS-Logo-32x32.png"
            //};

            // Create push button for UI. 
            PushButton pushButton = toolsPanel.AddItem(new PushButtonData(
                    AddinInfo.ButtonName,
                    AddinInfo.ButtonText,
                    commandPath,
                    "ExcelExporterImporter.Command")) as PushButton;

            // Create button from provided data. 
            //var TagWallButton = RevitPushButton.Create(TagWallButtonData); // change name to my addin button
        }
        #endregion
    }
}
