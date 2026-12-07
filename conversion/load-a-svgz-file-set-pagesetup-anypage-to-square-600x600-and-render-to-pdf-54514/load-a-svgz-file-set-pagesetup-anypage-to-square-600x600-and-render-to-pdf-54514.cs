// Task: Load a .svgz file, set PageSetup.AnyPage to square 600x600 and render to PDF as square600.pdf;
//       configure the format-specific rendering options before conversion; save the resulting artifact to a
//       local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input SVGZ file (must exist in the working directory)
        const string inputFile = "input.svgz";

        // Output PDF file
        const string outputFile = "square600.pdf";

        // Load the compressed SVGZ document
        using (var document = new SVGDocument(inputFile))
        {
            // Create PDF save options (inherits PdfRenderingOptions)
            var pdfOptions = new PdfSaveOptions();

            // Configure page size to a 600x600 square.
            // Margin of zero is used; adjust if needed.
            pdfOptions.PageSetup.AnyPage = new Page(new Size(600, 600), new Margin(0, 0, 0, 0));

            // Example of a format‑specific option (optional)
            pdfOptions.JpegQuality = 95;

            // Convert the SVGZ document to PDF using the configured options
            Converter.ConvertSVG(document, pdfOptions, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
