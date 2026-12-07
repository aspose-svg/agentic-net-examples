// Task: Convert an SVG to PDF with custom margins using PdfSaveOptions; save the resulting artifact to a
//       local file.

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
        // Load the source SVG file.
        using var document = new SVGDocument("input.svg");

        // Create PDF save options and set custom margins (10 units on each side).
        var options = new PdfSaveOptions();
        // The PageSetup.AnyPage property holds a Page object where margins can be defined.
        options.PageSetup.AnyPage = new Page(new Margin(10, 10, 10, 10));

        // Convert the SVG document to PDF using the configured options.
        Converter.ConvertSVG(document, options, "output.pdf");

        Console.WriteLine("Saved output.pdf");
    }
}
