// Task: Load a .svgz file, set PageSetup.AnyPage to 1024x1024 and render to PDF as large1024.pdf; configure
//       the format-specific rendering options before conversion; save the resulting artifact to a local
//       file.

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
        // Load the compressed SVGZ file.
        using (SVGDocument document = new SVGDocument("input.svgz"))
        {
            // Create PDF save options and configure the page size to 1024x1024.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            // AnyPage sets the size for all pages in the output PDF.
            pdfOptions.PageSetup.AnyPage = new Page(new Size(1024, 1024), new Margin(0, 0, 0, 0));

            // Convert the SVGZ document to PDF using the configured options.
            Converter.ConvertSVG(document, pdfOptions, "large1024.pdf");
        }

        Console.WriteLine("Saved large1024.pdf");
    }
}
