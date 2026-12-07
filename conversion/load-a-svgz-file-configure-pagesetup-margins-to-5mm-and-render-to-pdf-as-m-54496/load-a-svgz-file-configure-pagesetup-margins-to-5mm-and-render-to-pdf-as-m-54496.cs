// Task: Load a .svgz file, configure PageSetup margins to 5mm, and render to PDF as margins5mm.pdf;
//       configure the format-specific rendering options before conversion; save the resulting artifact to a
//       local file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;
using Color = System.Drawing.Color;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create PDF save options
            var options = new PdfSaveOptions();

            // Configure a white background for the PDF pages
            options.BackgroundColor = Color.White;

            // Configure margins of 5 mm on all sides
            var margin = new Margin(
                Unit.FromMillimeters(5),
                Unit.FromMillimeters(5),
                Unit.FromMillimeters(5),
                Unit.FromMillimeters(5));
            options.PageSetup.AnyPage = new Page(margin);

            // Convert the SVGZ document to PDF with the configured options
            Converter.ConvertSVG(document, options, "margins5mm.pdf");
        }

        Console.WriteLine("Saved margins5mm.pdf");
    }
}
