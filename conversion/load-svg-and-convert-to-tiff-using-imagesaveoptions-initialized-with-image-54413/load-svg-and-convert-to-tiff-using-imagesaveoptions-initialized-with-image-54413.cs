// Task: Load SVG and convert to TIFF using ImageSaveOptions initialized with ImageFormat.Tiff, then store
//       the resulting image file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (relative to the working directory)
        const string inputPath = "input.svg";

        // Path for the resulting TIFF image
        const string outputPath = "output.tiff";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Initialize ImageSaveOptions with TIFF format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Tiff);

            // Convert and save the SVG as a TIFF image
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
