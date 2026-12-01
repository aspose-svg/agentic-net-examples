// Task: Load four SVG inputs, render them to a PdfDevice as separate pages, and close device to produce PDF;
//       load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the
//       output device after writing the local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load the four SVG sources.
        using (SVGDocument doc1 = new SVGDocument("input.svg"))
        using (SVGDocument doc2 = new SVGDocument("shapes.svg"))
        using (SVGDocument doc3 = new SVGDocument("text.svg"))
        using (SVGDocument doc4 = new SVGDocument("input.svgz"))
        // Create the renderer and the PDF output device.
        using (SvgRenderer renderer = new SvgRenderer())
        using (PdfDevice device = new PdfDevice("merged.pdf"))
        {
            // Render each SVG document onto a separate PDF page.
            renderer.Render(device, doc1, doc2, doc3, doc4);
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
