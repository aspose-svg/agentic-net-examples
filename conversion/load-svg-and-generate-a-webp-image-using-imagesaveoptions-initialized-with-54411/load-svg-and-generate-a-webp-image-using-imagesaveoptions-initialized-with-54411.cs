// Task: Load SVG and generate a WebP image using ImageSaveOptions initialized with ImageFormat.Webp, then
//       write the file to disk.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using var document = new SVGDocument("input.svg");

        // Initialize save options for WebP format
        var options = new ImageSaveOptions(ImageFormat.Webp);

        // Convert and save the image as WebP
        Converter.ConvertSVG(document, options, "output.webp");

        // Inform the user about the generated file
        Console.WriteLine("Saved output.webp");
    }
}
