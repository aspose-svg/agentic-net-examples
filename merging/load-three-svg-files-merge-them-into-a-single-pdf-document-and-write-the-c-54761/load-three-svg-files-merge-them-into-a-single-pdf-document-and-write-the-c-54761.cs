// Task: Load three SVG files, merge them into a single PDF document, and write the combined PDF to disk.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load the three SVG files from the working directory.
        using (SVGDocument doc1 = new SVGDocument("input.svg"))
        using (SVGDocument doc2 = new SVGDocument("shapes.svg"))
        using (SVGDocument doc3 = new SVGDocument("text.svg"))
        // Create the SVG renderer.
        using (SvgRenderer renderer = new SvgRenderer())
        // Create a PDF device that writes to "merged.pdf".
        using (PdfDevice pdfDevice = new PdfDevice("merged.pdf"))
        {
            // Render each SVG document as a separate page in the PDF.
            renderer.Render(pdfDevice, doc1, doc2, doc3);
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
