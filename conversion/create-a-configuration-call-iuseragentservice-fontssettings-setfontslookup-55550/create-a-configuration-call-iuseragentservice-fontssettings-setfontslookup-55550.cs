// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for
//       handwrittenFonts before loading local signature.svg, then render to PNG with ImageSaveOptions and
//       save the file.

using System;
using System.IO;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Ensure the custom fonts folder exists.
        const string fontsFolder = "handwrittenFonts";
        Directory.CreateDirectory(fontsFolder);

        // If the folder is empty, copy a system font into it.
        if (!Directory.EnumerateFiles(fontsFolder, "*.*", SearchOption.TopDirectoryOnly)
                     .Any(f => f.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) ||
                               f.EndsWith(".otf", StringComparison.OrdinalIgnoreCase)))
        {
            string systemFontsPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string firstFont = Directory.GetFiles(systemFontsPath, "*.ttf")
                                        .FirstOrDefault()
                             ?? Directory.GetFiles(systemFontsPath, "*.otf").FirstOrDefault();

            if (firstFont != null)
            {
                string dest = Path.Combine(fontsFolder, Path.GetFileName(firstFont));
                File.Copy(firstFont, dest, true);
            }
        }

        // Create a simple SVG file named signature.svg if it does not exist.
        const string svgPath = "signature.svg";
        if (!File.Exists(svgPath))
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                                "<text x='10' y='50' font-family='Handwritten' font-size='40'>Signature</text>" +
                                "</svg>";
            File.WriteAllText(svgPath, svgContent);
        }

        // Configure the environment and set the custom fonts lookup folder.
        using (Configuration configuration = new Configuration())
        {
            // Get the user‑agent service to adjust font handling.
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Point the service to the folder that contains handwritten fonts.
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the configured environment.
            using (SVGDocument document = new SVGDocument(svgPath, configuration))
            {
                // Prepare PNG save options (default format is PNG).
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result.
                const string outputPath = "signature.png";
                Converter.ConvertSVG(document, saveOptions, outputPath);

                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
