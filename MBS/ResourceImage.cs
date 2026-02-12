using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;

namespace MBS
{
    /// <summary>
    /// Get embedded resource image from this assembly. 
    /// </summary>
    public class ResourceImage
    {
        public static ImageSource GetImageSource(string imageName, int? decodePixelWidth = null, int? decodePixelHeight = null)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var assemblyLocation = Path.GetDirectoryName(assembly.Location);
            // Navigate up to the base project directory from bin\Debug or bin\Release
            var projectBaseDirectory = Directory.GetParent(assemblyLocation).Parent?.Parent?.FullName;

            if (projectBaseDirectory == null)
            {
                throw new InvalidOperationException("Unable to determine the project base directory.");
            }

            // Build the path to the Images folder
            var imagePath = Path.Combine(projectBaseDirectory, "Images", imageName);

            if (!File.Exists(imagePath))
            {
                //throw new FileNotFoundException($"Image file '{imagePath}' not found.");
                MessageBox.Show($"Image file '{imagePath}' not found.", "Error");
            }

            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(imagePath, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;

            if (decodePixelWidth.HasValue)
                image.DecodePixelWidth = decodePixelWidth.Value;
            if (decodePixelHeight.HasValue)
                image.DecodePixelHeight = decodePixelHeight.Value;

            image.EndInit();
            image.Freeze(); // safe to share across threads
            return image;
        }
    }
}
