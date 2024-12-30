using System.Windows.Media.Imaging;

namespace MBS
{
    /// <summary>
    /// Get embedded resource image from this assembly. 
    /// </summary>
    public class ResourceImage
    {
        public static BitmapImage GetIcon(string name)
        {
            var stream = ResourceAssembly.GetAssembly().GetManifestResourceStream(ResourceAssembly.GetNamespace() + "Images." + name);

            var image = new BitmapImage();

            // Construct and return the image 
            image.BeginInit();
            image.StreamSource = stream;
            image.EndInit();

            // Return constructed BitmapImage. 
            return image;
        }
    }
}
