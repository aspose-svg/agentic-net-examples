// Task: Load a .svgz file, apply SizingType.FitContent with custom margins 2mm and render to PDF as
//       fitmargin2mm.pdf; configure the format-specific rendering options before conversion; save the
//       resulting artifact to a local file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;
using Color = System.Drawing.Color;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create PDF save options and configure format‑specific settings
            var options = new PdfSaveOptions
            {
                // Example format‑specific option
                BackgroundColor = Color.White,
                JpegQuality = 80
            };

            // Apply FitContent sizing with 2 mm margins on all sides
            options.PageSetup.Sizing = SizingType.FitContent;
            var margin = new Margin(
                Unit.FromMillimeters(2),
                Unit.FromMillimeters(2),
                Unit.FromMillimeters(2),
                Unit.FromMillimeters(2));
            options.PageSetup.AnyPage = new Page(margin);

            // Convert the SVGZ document to PDF
            Converter.ConvertSVG(document, options, "fitmargin2mm.pdf");
        }

        Console.WriteLine("Saved fitmargin2mm.pdf");
    }
}
