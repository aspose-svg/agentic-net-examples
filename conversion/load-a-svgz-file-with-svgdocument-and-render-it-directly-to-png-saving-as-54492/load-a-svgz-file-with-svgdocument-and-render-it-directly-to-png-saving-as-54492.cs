// Task: Load a .svgz file with SVGDocument and render it directly to PNG, saving as output.png.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create default image save options (PNG is the default format)
            var options = new ImageSaveOptions();

            // Convert and save the SVGZ content as a PNG image
            Converter.ConvertSVG(document, options, "output.png");
        }

        Console.WriteLine("Saved output.png");
    }
}
