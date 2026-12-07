// Task: Load a .svgz file, set PageSetup.AnyPage to custom dimensions 800x600, and render to PDF as
//       custom800x600.pdf; configure the format-specific rendering options before conversion; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create PDF save options and configure page size to 800x600
            var pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSetup.AnyPage = new Page(new Size(800, 600));
            // Example of a format‑specific option (JPEG quality for embedded images)
            pdfOptions.JpegQuality = 95;

            // Convert the SVGZ document to PDF using the configured options
            Converter.ConvertSVG(document, pdfOptions, "custom800x600.pdf");
        }

        Console.WriteLine("Saved custom800x600.pdf");
    }
}
