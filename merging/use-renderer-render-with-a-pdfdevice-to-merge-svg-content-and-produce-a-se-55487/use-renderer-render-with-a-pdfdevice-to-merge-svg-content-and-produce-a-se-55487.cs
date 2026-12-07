// Task: Use Renderer.Render with a PdfDevice to merge SVG content and produce a searchable PDF preserving
//       vector graphics; load each file as an SVGDocument, pass the documents together to
//       SvgRenderer.Render, and dispose the output device after writing the local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load each SVG file (including the compressed SVGZ) as an SVGDocument.
        using (SVGDocument doc1 = new SVGDocument("input.svg"))
        using (SVGDocument doc2 = new SVGDocument("shapes.svg"))
        using (SVGDocument doc3 = new SVGDocument("text.svg"))
        using (SVGDocument doc4 = new SVGDocument("input.svgz"))
        {
            // Create the renderer that can process SVG documents.
            using (SvgRenderer renderer = new SvgRenderer())
            {
                // Create a PDF device that writes the merged output to a file.
                using (PdfDevice device = new PdfDevice("merged.pdf"))
                {
                    // Render all SVG documents; each becomes a separate page in the PDF.
                    renderer.Render(device, doc1, doc2, doc3, doc4);
                }
            }
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
