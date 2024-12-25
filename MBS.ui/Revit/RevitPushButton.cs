namespace MBS.ui
{
    using Autodesk.Revit.UI;
    using core;
    using res;
    using System;
    /// <summary>
    /// The Revit push botton methods. 
    /// </summary>
    public static class RevitPushButton
    {
        #region

        /// <summary>
        /// Create the push button basd on data provided in <see cref="RevitPushButtonDataModel"/>.
        /// </summary>
        /// <param name="data">The data. </param>
        /// <returns></returns>
        public static PushButton Create(RevitPushButtonDataModel data)
        {
            // The button name based on uniqe identifier.
            var btnDataName = Guid.NewGuid().ToString();

            var btnData = new PushButtonData(btnDataName, data.Label, CoreAssembly.GetAssemblyLocation(),
                data.CommandNamespacePath)
            {
                LargeImage = ResourceImage.GetIcon(data.IconImageName)
            };

            // Return created button and host it on panel provided in required data model.
            return data.Panel.AddItem(btnData) as PushButton;
        }    

        #endregion
    }
}
