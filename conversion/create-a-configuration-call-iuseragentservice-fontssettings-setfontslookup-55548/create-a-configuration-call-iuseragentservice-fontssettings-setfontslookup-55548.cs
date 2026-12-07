// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for euroFonts, set
//       IUserAgentService.CharSet to ISO-8859-15 for matching input bytes without conflicting encoding
//       declarations before loading local euro.svg, then render to PNG with ImageSaveOptions and save the
//       file.

using System;
using System.IO;
using System.Linq;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Register code page provider for ISO-8859-15 encoding
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        // Create a simple SVG containing the Euro sign.
        const string svgPath = "euro.svg";
        string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                            "<text x='10' y='50' font-family='Arial' font-size='40'>€</text>" +
                            "</svg>";
        File.WriteAllText(svgPath, svgContent, Encoding.GetEncoding("ISO-8859-15"));

        // Prepare a folder for custom fonts (populate it if empty).
        const string fontsFolder = "euroFonts";
        Directory.CreateDirectory(fontsFolder);
        if (!Directory.GetFiles(fontsFolder, "*.ttf").Any() && !Directory.GetFiles(fontsFolder, "*.otf").Any())
        {
            string systemFonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            var firstFont = Directory.GetFiles(systemFonts, "*.ttf").FirstOrDefault()
                           ?? Directory.GetFiles(systemFonts, "*.otf").FirstOrDefault();
            if (firstFont != null)
            {
                File.Copy(firstFont, Path.Combine(fontsFolder, Path.GetFileName(firstFont)), overwrite: true);
            }
        }

        // Configure the environment: set font lookup folder and character set.
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);
            userAgentService.CharSet = "ISO-8859-15";

            // Load the SVG document with the configured settings.
            using (SVGDocument document = new SVGDocument(svgPath, configuration))
            {
                // Use default PNG format; ImageSaveOptions defaults to PNG.
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG.
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
