// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for corporateFonts
//       before loading local corporateLogo.svg, then render to PNG with ImageSaveOptions and save the file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Prepare a simple corporate logo SVG (if it does not exist)
        const string svgFileName = "corporateLogo.svg";
        if (!File.Exists(svgFileName))
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                                "<rect width='200' height='100' fill='lightgray'/>" +
                                "<text x='100' y='55' font-family='Arial' font-size='24' text-anchor='middle' fill='black'>Corp</text>" +
                                "</svg>";
            File.WriteAllText(svgFileName, svgContent);
        }

        // Ensure the custom fonts folder exists (it may be empty)
        const string fontsFolder = "corporateFonts";
        Directory.CreateDirectory(fontsFolder);

        // If the folder is empty, copy a system font into it so that rendering can find a font
        var existingFonts = Directory.GetFiles(fontsFolder, "*.*", SearchOption.TopDirectoryOnly);
        if (existingFonts.Length == 0)
        {
            string systemFontsPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            // Prefer .ttf, fall back to .otf
            string[] candidates = Directory.GetFiles(systemFontsPath, "*.ttf");
            if (candidates.Length == 0)
                candidates = Directory.GetFiles(systemFontsPath, "*.otf");

            if (candidates.Length > 0)
            {
                string sourceFont = candidates[0];
                string destFont = Path.Combine(fontsFolder, Path.GetFileName(sourceFont));
                File.Copy(sourceFont, destFont, overwrite: true);
            }
        }

        // Configure the environment and set the custom fonts lookup folder
        using (Configuration configuration = new Configuration())
        {
            // Get the user‑agent service from the configuration
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();

            // Point the service to the corporate fonts folder
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the configured environment
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare PNG save options (default format is PNG)
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Convert the SVG to PNG and save the result
                const string outputFile = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputFile);

                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
