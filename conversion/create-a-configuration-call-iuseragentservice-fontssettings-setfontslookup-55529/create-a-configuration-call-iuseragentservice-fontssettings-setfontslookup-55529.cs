// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for customFonts
//       before loading local textGraphic.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Prepare a simple SVG that uses text (fonts may be required)
        const string svgFileName = "textGraphic.svg";
        string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                            "<text x='10' y='50' font-family='Arial' font-size='24'>Hello Aspose</text>" +
                            "</svg>";
        File.WriteAllText(svgFileName, svgContent);

        // Create a folder that will be used as a custom fonts lookup location
        string fontsFolder = "customFonts";
        Directory.CreateDirectory(fontsFolder);

        // Ensure the folder contains at least one font file
        bool hasFont = Directory.GetFiles(fontsFolder, "*.*", SearchOption.TopDirectoryOnly)
                                .Any(f => f.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) ||
                                          f.EndsWith(".otf", StringComparison.OrdinalIgnoreCase));

        if (!hasFont)
        {
            string systemFonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string firstSystemFont = Directory.GetFiles(systemFonts, "*.ttf")
                                              .FirstOrDefault();

            if (firstSystemFont != null)
            {
                string dest = Path.Combine(fontsFolder, Path.GetFileName(firstSystemFont));
                File.Copy(firstSystemFont, dest, overwrite: true);
            }
        }

        // Configure the environment, set the custom fonts folder, then load the SVG
        using (Configuration configuration = new Configuration())
        {
            // Obtain the user‑agent service from the configuration
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Point the service to the custom fonts folder before loading the document
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the prepared configuration
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare image save options (PNG is default)
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result
                string outputFile = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputFile);

                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
