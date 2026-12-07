// Task: Load a .svgz file, set PageSetup.AnyPage to portrait orientation (595x842), and render to PDF as
//       portrait.pdf; configure the format-specific rendering options before conversion; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create PDF save options
            var pdfOptions = new PdfSaveOptions();

            // Set the page size to portrait (595 x 842 points)
            pdfOptions.PageSetup.AnyPage = new Page(new Size(595, 842));

            // Example of a format‑specific option (JPEG quality for embedded images)
            pdfOptions.JpegQuality = 95;

            // Convert the SVGZ document to PDF using the configured options
            Converter.ConvertSVG(document, pdfOptions, "portrait.pdf");
        }

        Console.WriteLine("Saved portrait.pdf");
    }
}
