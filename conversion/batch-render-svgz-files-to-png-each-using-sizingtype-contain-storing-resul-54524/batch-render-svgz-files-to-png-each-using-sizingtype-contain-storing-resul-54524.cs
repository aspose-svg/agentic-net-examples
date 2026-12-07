// Task: Batch render .svgz files to PNG, each using SizingType.Contain, storing results in containfolder;
//       configure the format-specific rendering options before conversion.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Folder where the PNG results will be stored
        const string outputFolder = "containfolder";
        Directory.CreateDirectory(outputFolder);

        // Find all .svgz files in the current working directory
        string[] svgzFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.svgz");

        foreach (string svgzPath in svgzFiles)
        {
            // Build output file name (same base name, .png extension) inside the output folder
            string baseName = Path.GetFileNameWithoutExtension(svgzPath);
            string outputPath = Path.Combine(outputFolder, baseName + ".png");

            // Load the compressed SVG document
            using (SVGDocument document = new SVGDocument(svgzPath))
            {
                // Configure image rendering options with Contain sizing
                ImageSaveOptions options = new ImageSaveOptions();
                // Optional page size – can be omitted if not needed
                options.PageSetup.AnyPage = new Page(new Size(2000, 2500));
                options.PageSetup.Sizing = SizingType.Contain;

                // Convert the SVGZ to PNG using the configured options
                Converter.ConvertSVG(document, options, outputPath);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
