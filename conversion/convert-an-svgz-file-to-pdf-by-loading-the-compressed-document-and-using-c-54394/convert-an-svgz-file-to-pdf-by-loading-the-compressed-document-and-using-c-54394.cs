// Task: Convert an SVGZ file to PDF by loading the compressed document and using Converter.ConvertSVG; save
//       the resulting artifact to a local file.

using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using System;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file from the working directory
        using (var document = new SVGDocument("input.svgz"))
        {
            // Initialize PDF save options (default settings)
            var options = new PdfSaveOptions();

            // Convert the SVGZ document to PDF and save the result
            Converter.ConvertSVG(document, options, "output.pdf");
        }

        // Inform the user about the generated file
        System.Console.WriteLine("Saved output.pdf");
    }
}
