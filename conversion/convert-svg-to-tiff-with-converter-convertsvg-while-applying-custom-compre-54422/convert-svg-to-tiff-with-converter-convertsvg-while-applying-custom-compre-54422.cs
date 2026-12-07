// Task: Convert SVG to TIFF with Converter.ConvertSVG while applying custom compression settings via
//       ImageSaveOptions; save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputPath = "input.svg";

        // Desired output TIFF file
        const string outputPath = "output.tiff";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create image save options for TIFF format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Tiff);

            // Apply custom compression (e.g., no compression)
            saveOptions.Compression = Compression.None;

            // Convert SVG to TIFF using the Converter facade
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
