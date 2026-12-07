// Task: Load a local SVG document, configure page dimensions in PdfRenderingOptions, construct a PdfDevice
//       with those options, call SVGDocument.RenderTo(device), and save the PDF.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the SVG document from the local file "input.svg"
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create PDF rendering options and set a custom page size (e.g., 600x800 points)
            PdfRenderingOptions pdfOptions = new PdfRenderingOptions();
            pdfOptions.PageSetup.AnyPage = new Page(new Size(600, 800));

            // Create a PDF device that writes to "output.pdf" using the options above
            using (IDevice device = new PdfDevice(pdfOptions, "output.pdf"))
            {
                // Render the SVG document to the PDF device
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.pdf");
    }
}
