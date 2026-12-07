// Task: Export an SVG to BMP without scaling using ImageSaveOptions.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create ImageSaveOptions specifying BMP format.
            // Default rendering options preserve the original SVG size (no scaling).
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);

            // Convert the SVG to BMP and save as output.bmp
            Converter.ConvertSVG(document, options, "output.bmp");
        }

        Console.WriteLine("Saved output.bmp");
    }
}
