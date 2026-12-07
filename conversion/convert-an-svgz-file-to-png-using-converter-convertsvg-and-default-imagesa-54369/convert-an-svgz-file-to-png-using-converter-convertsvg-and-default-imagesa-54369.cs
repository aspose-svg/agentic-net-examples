// Task: Convert an SVGZ file to PNG using Converter.ConvertSVG and default ImageSaveOptions; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file.
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create default image save options (PNG is the default format).
            var options = new ImageSaveOptions();

            // Convert the SVGZ document to PNG.
            Converter.ConvertSVG(document, options, "output.png");
        }

        // Inform the user about the generated file.
        Console.WriteLine("Saved output.png");
    }
}
