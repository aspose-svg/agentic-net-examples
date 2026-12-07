// Task: Iterate over local SVGZ files, load each compressed document directly with SVGDocument, render to
//       PNG, and save each result in its own output subfolder.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Find all SVGZ files in the current working directory
        string[] svgzFiles = Directory.GetFiles(".", "*.svgz");

        foreach (string svgzPath in svgzFiles)
        {
            // Derive a folder name from the source file name (without extension)
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(svgzPath);
            string outputFolder = Path.Combine("output", fileNameWithoutExt);
            Directory.CreateDirectory(outputFolder);

            // Output PNG file path inside the dedicated folder
            string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".png");

            // Load the compressed SVGZ document directly
            using (SVGDocument document = new SVGDocument(svgzPath))
            {
                // Use default PNG options (ImageSaveOptions defaults to PNG)
                ImageSaveOptions options = new ImageSaveOptions();

                // Convert and save the PNG image
                Converter.ConvertSVG(document, options, outputPath);
            }

            // Inform the user about the created file
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
