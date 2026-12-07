// Task: Create a Configuration, read local minimal.css into IUserAgentService.UserStyleSheet, call
//       IUserAgentService.FontsSettings.SetFontsLookupFolder for minimalFonts before loading local
//       simple.svg, then render to PNG with ImageSaveOptions and save the file.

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
        // Prepare minimal.css if it does not exist.
        const string cssPath = "minimal.css";
        if (!File.Exists(cssPath))
        {
            File.WriteAllText(cssPath, "rect { fill: blue; }");
        }

        // Ensure the custom fonts folder exists and contains at least one font.
        const string fontsFolder = "minimalFonts";
        Directory.CreateDirectory(fontsFolder);

        bool hasFont = Directory.EnumerateFiles(fontsFolder, "*.ttf").Any() ||
                       Directory.EnumerateFiles(fontsFolder, "*.otf").Any();

        if (!hasFont)
        {
            string systemFonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            if (Directory.Exists(systemFonts))
            {
                string sourceFont = Directory.EnumerateFiles(systemFonts, "*.ttf").FirstOrDefault()
                                 ?? Directory.EnumerateFiles(systemFonts, "*.otf").FirstOrDefault();

                if (!string.IsNullOrEmpty(sourceFont))
                {
                    string destFont = Path.Combine(fontsFolder, Path.GetFileName(sourceFont));
                    File.Copy(sourceFont, destFont, overwrite: true);
                }
            }
        }

        // Prepare simple.svg if it does not exist.
        const string svgPath = "simple.svg";
        if (!File.Exists(svgPath))
        {
            const string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
                                      "<rect width='100' height='100' />" +
                                      "</svg>";
            File.WriteAllText(svgPath, svgContent);
        }

        // Create configuration and set up user‑agent service.
        using (var configuration = new Configuration())
        {
            var userAgentService = configuration.GetService<IUserAgentService>();

            // Assign the CSS content as the user style sheet.
            userAgentService.UserStyleSheet = File.ReadAllText(cssPath);

            // Register the custom fonts lookup folder (must be "minimalFonts").
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the configured environment.
            using (var document = new SVGDocument(svgPath, configuration))
            {
                // Prepare image save options (PNG is the default format).
                var saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result.
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
