// Task: Create a Configuration, call IUserAgentService.FontsSettings.SetFontsLookupFolder for customFolder,
//       set IUserAgentService.CharSet to ISO-8859-2 for matching input bytes without conflicting encoding
//       declarations before loading local regional.svg, then render to PNG with ImageSaveOptions and save
//       the file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Services;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Create a sample SVG file named regional.svg
        const string svgFile = "regional.svg";
        string svgContent =
            "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>" +
            "<rect width='200' height='100' fill='lightblue' />" +
            "<text x='10' y='55' font-family='Arial' font-size='24'>Regional</text>" +
            "</svg>";
        File.WriteAllText(svgFile, svgContent);

        // Prepare a custom fonts folder named "customFolder"
        string customFolder = "customFolder";
        Directory.CreateDirectory(customFolder);

        // Ensure the folder contains at least one font file
        string systemFonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string[] fontFiles = Directory.GetFiles(systemFonts, "*.ttf");
        if (fontFiles.Length > 0)
        {
            string sourceFont = fontFiles[0];
            string destFont = Path.Combine(customFolder, Path.GetFileName(sourceFont));
            if (!File.Exists(destFont))
                File.Copy(sourceFont, destFont);
        }
        else
        {
            // Fallback: create an empty placeholder font file (will still cause rendering error if truly empty)
            // In a real scenario, ensure a valid .ttf/.otf file is placed here.
            File.WriteAllText(Path.Combine(customFolder, "placeholder.ttf"), string.Empty);
        }

        // Configure the user‑agent service
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder("customFolder");
            userAgentService.CharSet = "ISO-8859-2";

            // Load the SVG document with the configured environment
            using (SVGDocument document = new SVGDocument(svgFile, configuration))
            {
                // Set up PNG save options (default format is PNG)
                ImageSaveOptions saveOptions = new ImageSaveOptions();

                // Render and save the PNG file
                Converter.ConvertSVG(document, saveOptions, "output.png");
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
