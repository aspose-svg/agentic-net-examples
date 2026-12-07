// Task: Load a .svgz file, set PageSetup.AnyPage to landscape orientation (842x595), and render to PNG as
//       landscape.png; configure the format-specific rendering options before conversion; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create image save options (PNG is the default format)
            var options = new ImageSaveOptions();

            // Set page size to landscape orientation (842 × 595 points)
            options.PageSetup.AnyPage = new Page(new Size(842, 595));

            // Convert the SVGZ to PNG using the configured options
            Converter.ConvertSVG(document, options, "landscape.png");
        }

        Console.WriteLine("Saved landscape.png");
    }
}
