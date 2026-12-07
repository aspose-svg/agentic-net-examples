// Task: Load a local SVG document, set ImageSaveOptions.Format to ImageFormat.Webp, call
//       Converter.ConvertSVG, and save the resulting image file.

using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;
using System;

class Program
{
    static void Main()
    {
        // Load the local SVG document.
        using var document = new SVGDocument("input.svg");

        // Create image save options and set the output format to WebP.
        var options = new ImageSaveOptions();
        options.Format = ImageFormat.Webp;

        // Convert the SVG to a WebP image and save it.
        Converter.ConvertSVG(document, options, "output.webp");

        // Inform the user about the generated file.
        System.Console.WriteLine("Saved output.webp");
    }
}
