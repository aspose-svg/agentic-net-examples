// Task: Iterate over local SVGZ files, load each compressed document directly with SVGDocument, render to
//       JPG, and save each result in its own output subfolder.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using ImageFormat = Aspose.Svg.Rendering.Image.ImageFormat;

class Program
{
    static void Main()
    {
        // Find all .svgz files in the current working directory
        string[] svgzFiles = Directory.GetFiles(".", "*.svgz");

        foreach (string svgzPath in svgzFiles)
        {
            // Base name without extension (e.g., "input" from "input.svgz")
            string baseName = Path.GetFileNameWithoutExtension(svgzPath);

            // Create a dedicated output subfolder for this file
            string outFolder = Path.Combine("output", baseName);
            Directory.CreateDirectory(outFolder);

            // Output JPG file path inside the subfolder
            string outJpgPath = Path.Combine(outFolder, baseName + ".jpg");

            // Load the compressed SVGZ document directly
            using (SVGDocument document = new SVGDocument(svgzPath))
            {
                // Configure image save options for JPEG output
                var saveOptions = new ImageSaveOptions();
                saveOptions.Format = ImageFormat.Jpeg;

                // Convert and save the SVGZ as a JPEG image
                Converter.ConvertSVG(document, saveOptions, outJpgPath);
            }

            Console.WriteLine($"Saved {outJpgPath}");
        }
    }
}
