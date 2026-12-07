// Task: Load a .svgz file, render to JPG with default rendering options, saving as default.jpg.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file.
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create image save options with default settings.
            // Set the output format to JPEG.
            var options = new ImageSaveOptions(ImageFormat.Jpeg);

            // Convert and save the SVGZ content as a JPEG image.
            Converter.ConvertSVG(document, options, "default.jpg");
        }

        Console.WriteLine("Saved default.jpg");
    }
}
