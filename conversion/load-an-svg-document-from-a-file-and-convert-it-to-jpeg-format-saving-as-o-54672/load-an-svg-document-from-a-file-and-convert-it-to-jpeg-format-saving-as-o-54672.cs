// Task: Load an SVG document from a file and convert it to JPEG format, saving as output.jpeg.

using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;
using System;

class Program
{
    static void Main()
    {
        // Load the SVG document from the input file
        using var document = new SVGDocument("input.svg");

        // Create image save options for JPEG format
        var options = new ImageSaveOptions(ImageFormat.Jpeg);

        // Convert the SVG to JPEG and save the result
        Converter.ConvertSVG(document, options, "output.jpeg");

        // Inform the user
        System.Console.WriteLine("Saved output.jpeg");
    }
}
