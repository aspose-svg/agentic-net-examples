// Task: Load an SVG document from a file and convert it to PDF format, saving as output.pdf.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";

        // Desired PDF output file
        const string outputPath = "output.pdf";

        // Load the SVG document and convert it to PDF
        using (var document = new SVGDocument(inputPath))
        {
            var options = new PdfSaveOptions(); // default options
            Converter.ConvertSVG(document, options, outputPath);
        }

        Console.WriteLine("Saved output.pdf");
    }
}
