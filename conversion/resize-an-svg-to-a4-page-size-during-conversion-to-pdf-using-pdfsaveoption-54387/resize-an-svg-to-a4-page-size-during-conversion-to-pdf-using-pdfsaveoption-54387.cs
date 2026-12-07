// Task: Resize an SVG to A4 page size during conversion to PDF using PdfSaveOptions; save the resulting
//       artifact to a local file.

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
        // Load the source SVG file
        using var document = new SVGDocument("input.svg");

        // Create PDF save options
        var options = new PdfSaveOptions();

        // Set the output page size to A4 (794 x 1122 pixels at 96 DPI)
        options.PageSetup.AnyPage = new Page(new Size(794, 1122));

        // Convert the SVG to PDF with the specified page size
        Converter.ConvertSVG(document, options, "output.pdf");

        // Inform the user
        Console.WriteLine("Saved output.pdf");
    }
}
