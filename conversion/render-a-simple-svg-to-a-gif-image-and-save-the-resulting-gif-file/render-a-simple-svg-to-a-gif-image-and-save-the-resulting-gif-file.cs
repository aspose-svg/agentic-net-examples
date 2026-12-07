// Task: Render a simple SVG to a GIF image and save the resulting GIF file.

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
        const string inputFile = "input.svg";
        // Output GIF file
        const string outputFile = "output.gif";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Configure save options for GIF format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Gif);

            // Convert and save the SVG as a GIF image
            Converter.ConvertSVG(document, saveOptions, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
