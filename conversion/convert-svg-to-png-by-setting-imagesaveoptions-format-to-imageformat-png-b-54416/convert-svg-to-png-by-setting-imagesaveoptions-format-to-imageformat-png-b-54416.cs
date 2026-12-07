// Task: Convert SVG to PNG by setting ImageSaveOptions.Format to ImageFormat.Png before invoking
//       Converter.ConvertSVG; save the resulting artifact to a local file.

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

        // Output PNG file
        const string outputPath = "output.png";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create image save options and explicitly set the format to PNG
            ImageSaveOptions options = new ImageSaveOptions();
            options.Format = ImageFormat.Png;

            // Convert SVG to PNG
            Converter.ConvertSVG(document, options, outputPath);
        }

        Console.WriteLine("Saved output.png");
    }
}
