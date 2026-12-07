// Task: Iterate over a folder of .svgz files, render each directly to PNG, saving to an images subfolder.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Current working directory – contains the .svgz files.
        string workDir = Directory.GetCurrentDirectory();

        // Output subfolder for PNG images.
        string imagesDir = Path.Combine(workDir, "images");
        Directory.CreateDirectory(imagesDir);

        // Find all .svgz files in the working directory.
        string[] svgzFiles = Directory.GetFiles(workDir, "*.svgz");

        foreach (string svgzPath in svgzFiles)
        {
            // Load the compressed SVGZ document.
            using (var document = new SVGDocument(svgzPath))
            {
                // Prepare default PNG save options.
                var saveOptions = new ImageSaveOptions(); // PNG is default.

                // Build output file name (same base name, .png extension) inside images folder.
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(svgzPath);
                string outputPath = Path.Combine(imagesDir, fileNameWithoutExt + ".png");

                // Convert and save the PNG.
                Converter.ConvertSVG(document, saveOptions, outputPath);

                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
