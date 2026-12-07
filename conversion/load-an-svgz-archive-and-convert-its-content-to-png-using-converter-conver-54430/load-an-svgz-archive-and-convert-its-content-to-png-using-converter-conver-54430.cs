// Task: Load an SVGZ archive and convert its content to PNG using Converter.ConvertSVG with
//       ImageSaveOptions; save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file.
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create image save options (PNG is the default format).
            var options = new ImageSaveOptions();

            // Convert the SVGZ content to a PNG image.
            Converter.ConvertSVG(document, options, "output.png");
        }

        Console.WriteLine("Saved output.png");
    }
}
