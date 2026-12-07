// Task: Apply a custom background color while converting SVG to GIF using ImageSaveOptions; save the
//       resulting artifact to a local file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output GIF file
        const string outputFile = "output.gif";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create image save options for GIF format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Gif);

            // Apply a custom background color (e.g., Gainsboro)
            saveOptions.BackgroundColor = Color.Gainsboro;

            // Convert SVG to GIF with the specified options
            Converter.ConvertSVG(document, saveOptions, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
