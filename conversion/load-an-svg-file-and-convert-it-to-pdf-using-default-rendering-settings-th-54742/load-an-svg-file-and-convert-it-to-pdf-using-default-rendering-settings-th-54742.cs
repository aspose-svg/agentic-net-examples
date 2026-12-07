// Task: Load an SVG file and convert it to PDF using default rendering settings, then save the PDF.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Use default PDF save options
            var pdfOptions = new PdfSaveOptions();

            // Convert the SVG document to PDF and save it
            Converter.ConvertSVG(document, pdfOptions, "output.pdf");
        }

        // Inform the user that the PDF has been created
        Console.WriteLine("Saved output.pdf");
    }
}
