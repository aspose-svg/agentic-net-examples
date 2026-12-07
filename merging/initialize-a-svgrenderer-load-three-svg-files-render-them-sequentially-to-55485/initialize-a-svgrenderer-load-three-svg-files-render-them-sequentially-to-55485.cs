// Task: Initialize a SvgRenderer, load three SVG files, render them sequentially to a PdfDevice, then close
//       it; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose
//       the output device after writing the local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Input SVG files (must exist in the working directory)
        string svgPath1 = "input.svg";
        string svgPath2 = "shapes.svg";
        string svgPath3 = "text.svg";

        // Output PDF file
        string outputPdf = "merged.pdf";

        // Load the three SVG documents
        using (SVGDocument doc1 = new SVGDocument(svgPath1))
        using (SVGDocument doc2 = new SVGDocument(svgPath2))
        using (SVGDocument doc3 = new SVGDocument(svgPath3))
        {
            // Create the renderer
            using (SvgRenderer renderer = new SvgRenderer())
            {
                // Create the PDF rendering device
                using (PdfDevice device = new PdfDevice(outputPdf))
                {
                    // Render all documents sequentially; each becomes a separate PDF page
                    renderer.Render(device, doc1, doc2, doc3);
                }
            }
        }

        Console.WriteLine($"Saved {outputPdf}");
    }
}
