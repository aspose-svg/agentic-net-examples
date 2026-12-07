// Task: Load a .svgz file, render to PDF with default rendering options, saving as default.pdf.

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
            // Use default PDF save options
            var options = new PdfSaveOptions();

            // Convert and save as PDF with default settings
            Converter.ConvertSVG(document, options, "default.pdf");
        }

        Console.WriteLine("Saved default.pdf");
    }
}
