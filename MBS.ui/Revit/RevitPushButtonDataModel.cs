namespace MBS.ui
{
    using Autodesk.Revit.UI;
    /// <summary>
    /// Represent Revit push button data model.
    /// </summary>
    public class RevitPushButtonDataModel
    {
        #region public methods
        /// <summary>
        /// Gets or sets the label of the button. 
        /// </summary>
        /// <value>
        /// The label of the button.
        /// </value> 
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the panel on which button is hosted.
        /// </summary>
        /// <value>
        /// The panel. 
        /// </value>
        public RibbonPanel Panel { get; set; }
        
        public string CommandNamespacePath {  get; set; }
        
        public string Tooltip { get; set; }

        public string IconImageName {  get; set; }

        public string TooltipImageName { get; set; }

        #endregion

        #region constructor 
        /// <summary>
        /// Default constructor.
        /// Initializes a new instance of the <see cref="RevitPushButtonDataModel"/> class.
        /// </summary>
        /// 
        public RevitPushButtonDataModel()
        {
        
        }
        #endregion
    }
}
