// Task: Load a .svgz file with SVGDocument and render it directly to PDF, saving as output.pdf.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file. The constructor can read .svgz directly.
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create PDF save options (default settings are sufficient for this task).
            var options = new PdfSaveOptions();

            // Convert the SVG document to PDF and save it as output.pdf.
            Converter.ConvertSVG(document, options, "output.pdf");
        }

        // Inform the user that the PDF has been created.
        Console.WriteLine("Saved output.pdf");
    }
}
