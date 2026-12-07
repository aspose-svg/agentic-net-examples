// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for systemFonts
//       before loading local annotation.svg, then render to PNG with ImageSaveOptions and save the file.

using System;
using System.IO;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Ensure a folder for custom fonts exists (can be empty initially)
        string fontsFolder = "systemFonts";
        Directory.CreateDirectory(fontsFolder);

        // Copy a system font into the folder if possible (helps avoid "no font found" errors)
        string systemFontsPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        if (Directory.Exists(systemFontsPath))
        {
            string[] ttfFiles = Directory.GetFiles(systemFontsPath, "*.ttf");
            if (ttfFiles.Length > 0)
            {
                string sourceFont = ttfFiles[0];
                string destFont = Path.Combine(fontsFolder, Path.GetFileName(sourceFont));
                File.Copy(sourceFont, destFont, true);
            }
        }

        // Create a simple SVG file named annotation.svg if it does not exist
        const string svgFileName = "annotation.svg";
        if (!File.Exists(svgFileName))
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
                                "<text x='10' y='50' font-family='Arial' font-size='24'>Sample</text>" +
                                "</svg>";
            File.WriteAllText(svgFileName, svgContent);
        }

        // Configure the environment and set the custom fonts lookup folder
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the configured environment
            using (SVGDocument document = new SVGDocument(svgFileName, configuration))
            {
                // Prepare image save options (PNG is default)
                ImageSaveOptions saveOptions = new ImageSaveOptions();
                saveOptions.BackgroundColor = Color.White; // optional background

                // Render the SVG to a PNG file
                string outputPath = "output.png";
                Converter.ConvertSVG(document, saveOptions, outputPath);

                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
