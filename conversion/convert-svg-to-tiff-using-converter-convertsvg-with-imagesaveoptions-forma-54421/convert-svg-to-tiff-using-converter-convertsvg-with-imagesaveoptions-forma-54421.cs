// Task: Convert SVG to TIFF using Converter.ConvertSVG with ImageSaveOptions.Format set to TIFF and default
//       compression; save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";

        // Desired output TIFF file
        const string outputPath = "output.tiff";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create save options for TIFF format (default compression is used)
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

            // Convert the SVG to TIFF and save the result
            Converter.ConvertSVG(document, options, outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
