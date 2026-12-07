// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for embeddedFonts
//       before loading local logo.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Ensure a simple SVG file named "logo.svg" exists.
        const string svgFileName = "logo.svg";
        if (!File.Exists(svgFileName))
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                                "<text x='10' y='55' font-family='Arial' font-size='24'>Logo</text>" +
                                "</svg>";
            File.WriteAllText(svgFileName, svgContent);
        }

        // Ensure the required fonts folder exists and contains at least one font.
        string fontsFolder = "embeddedFonts";
        Directory.CreateDirectory(fontsFolder);

        bool hasFont = Directory.EnumerateFiles(fontsFolder, "*.ttf").Any() ||
                       Directory.EnumerateFiles(fontsFolder, "*.otf").Any();

        if (!hasFont)
        {
            string systemFonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string fontToCopy = Directory.EnumerateFiles(systemFonts, "*.ttf").FirstOrDefault()
                                ?? Directory.EnumerateFiles(systemFonts, "*.otf").FirstOrDefault();

            if (fontToCopy != null)
            {
                string destPath = Path.Combine(fontsFolder, Path.GetFileName(fontToCopy));
                File.Copy(fontToCopy, destPath, true);
            }
        }

        // Create a configuration and set up the user‑agent service.
        using (Configuration configuration = new Configuration())
        {
            // Get the IUserAgentService from the configuration.
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Point the service to the fonts lookup folder before loading the SVG.
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the configured environment.
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare PNG save options (default format is PNG).
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result.
                string outputFile = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputFile);

                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
