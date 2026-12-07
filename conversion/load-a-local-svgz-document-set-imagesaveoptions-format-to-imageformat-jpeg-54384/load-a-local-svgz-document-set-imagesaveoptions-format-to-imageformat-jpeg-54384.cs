// Task: Load a local SVGZ document, set ImageSaveOptions.Format to ImageFormat.Jpeg, call
//       Converter.ConvertSVG, and save the resulting image file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using var document = new SVGDocument("input.svgz");

        // Create image save options and set the output format to JPEG
        var options = new ImageSaveOptions();
        options.Format = ImageFormat.Jpeg;

        // Convert the SVGZ document to a JPEG image
        Converter.ConvertSVG(document, options, "output.jpg");

        // Inform the user about the generated file
        Console.WriteLine("Saved output.jpg");
    }
}
