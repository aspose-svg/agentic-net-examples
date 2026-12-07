// Task: Convert a compressed SVGZ file to PDF by loading, rendering, and saving the output PDF.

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
            // Initialize PDF save options (default configuration)
            var options = new PdfSaveOptions();

            // Convert the SVGZ document to PDF and save the result
            Converter.ConvertSVG(document, options, "output.pdf");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.pdf");
    }
}
