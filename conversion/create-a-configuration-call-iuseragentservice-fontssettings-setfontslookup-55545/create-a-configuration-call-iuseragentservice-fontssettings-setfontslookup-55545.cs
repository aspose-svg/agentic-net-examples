// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for artisticFonts
//       before loading local illustration.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Prepare a simple SVG file named illustration.svg
        const string svgFileName = "illustration.svg";
        string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                            "<text x='10' y='55' font-family='Arial' font-size='24'>Hello</text>" +
                            "</svg>";
        File.WriteAllText(svgFileName, svgContent);

        // Create a folder that will be used as the custom fonts lookup folder
        const string fontsFolder = "artisticFonts";
        Directory.CreateDirectory(fontsFolder);

        // Populate the custom fonts folder with at least one system font (if available)
        try
        {
            string systemFontsPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            if (Directory.Exists(systemFontsPath))
            {
                string sampleFont = Directory.GetFiles(systemFontsPath, "*.ttf")
                                             .FirstOrDefault();
                if (!string.IsNullOrEmpty(sampleFont))
                {
                    string destFont = Path.Combine(fontsFolder, Path.GetFileName(sampleFont));
                    File.Copy(sampleFont, destFont, overwrite: true);
                }
            }
        }
        catch
        {
            // If copying a system font fails, continue – the folder may already contain fonts.
        }

        // Configure the environment and set the custom fonts folder before loading the SVG
        using (var configuration = new Configuration())
        {
            // Get the user‑agent service from the configuration
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Point the service to the folder that contains custom fonts
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the configured environment
            using (var document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare image save options (PNG is the default format)
                var saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
