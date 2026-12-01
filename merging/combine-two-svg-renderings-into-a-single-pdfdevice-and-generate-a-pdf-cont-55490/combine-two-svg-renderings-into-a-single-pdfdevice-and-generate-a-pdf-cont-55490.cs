// Task: Combine two SVG renderings into a single PdfDevice and generate a PDF containing both graphics on
//       separate pages; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render,
//       and dispose the output device after writing the local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load the first SVG file.
        using (SVGDocument doc1 = new SVGDocument("input.svg"))
        // Load the second SVG file.
        using (SVGDocument doc2 = new SVGDocument("shapes.svg"))
        // Create the renderer that will process SVG documents.
        using (SvgRenderer renderer = new SvgRenderer())
        // Create a PDF device that writes to "merged.pdf".
        using (PdfDevice device = new PdfDevice("merged.pdf"))
        {
            // Render both SVG documents; each will appear on a separate PDF page.
            renderer.Render(device, doc1, doc2);
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
