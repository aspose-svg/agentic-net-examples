// Task: Generate a WebP image from SVG using Converter.ConvertSVG with ImageSaveOptions.Format set to WebP.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG file (must exist in the working directory)
        using var document = new SVGDocument("input.svg");

        // Create image save options and set the output format to WebP
        var options = new ImageSaveOptions(ImageFormat.Webp);
        // Alternatively:
        // options.Format = ImageFormat.Webp;

        // Convert the SVG to a WebP image
        Converter.ConvertSVG(document, options, "output.webp");

        Console.WriteLine("Saved output.webp");
    }
}
