// Task: Load an SVG and pass a new default ImageSaveOptions instance to Converter.ConvertSVG to write a
//       local PNG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";

        // Output PNG file
        const string outputPath = "output.png";

        // Load the SVG document
        using (var document = new SVGDocument(inputPath))
        {
            // Create default image save options (PNG is the default format)
            var saveOptions = new ImageSaveOptions();

            // Convert the SVG to PNG using the default options
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
