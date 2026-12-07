// Task: Load a .svgz file, configure PageSetup margins to 5mm, and render to PNG as margins5mm.png;
//       configure the format-specific rendering options before conversion; save the resulting artifact to a
//       local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file.
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create image save options for PNG output.
            var options = new ImageSaveOptions();

            // Configure page setup with 5 mm margins on all sides.
            // Use a positive page size (e.g., 1000 px square) and millimeter‑based margins.
            var margin = new Margin(
                Unit.FromMillimeters(5),
                Unit.FromMillimeters(5),
                Unit.FromMillimeters(5),
                Unit.FromMillimeters(5));

            options.PageSetup.AnyPage = new Page(new Size(1000, 1000), margin);

            // Convert the SVGZ document to PNG using the configured options.
            Converter.ConvertSVG(document, options, "margins5mm.png");
        }

        Console.WriteLine("Saved margins5mm.png");
    }
}
