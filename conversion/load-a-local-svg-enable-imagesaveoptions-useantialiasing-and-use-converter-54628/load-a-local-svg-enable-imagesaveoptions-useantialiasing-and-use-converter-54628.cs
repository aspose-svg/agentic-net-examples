// Task: Load a local SVG, enable ImageSaveOptions.UseAntialiasing, and use Converter.ConvertSVG to save a
//       BMP file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the local SVG file
        using var document = new SVGDocument("input.svg");

        // Create image save options for BMP format
        var options = new ImageSaveOptions(ImageFormat.Bmp);

        // Enable antialiasing for higher quality rendering
        options.UseAntialiasing = true;

        // Convert the SVG to BMP and save the result
        Converter.ConvertSVG(document, options, "output.bmp");

        Console.WriteLine("Saved output.bmp");
    }
}
