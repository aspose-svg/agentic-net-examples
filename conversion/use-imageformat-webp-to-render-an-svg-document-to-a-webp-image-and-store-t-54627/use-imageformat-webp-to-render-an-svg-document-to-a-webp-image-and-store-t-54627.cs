// Task: Use ImageFormat.Webp to render an SVG document to a WebP image and store the file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the SVG document from the working directory
        using var document = new SVGDocument("input.svg");

        // Configure image save options to use the WebP format
        var options = new ImageSaveOptions(ImageFormat.Webp);

        // Convert the SVG to a WebP image and save it
        Converter.ConvertSVG(document, options, "output.webp");

        // Inform the user about the generated file
        Console.WriteLine("Saved output.webp");
    }
}
