// Task: Initialize SvgRenderer, load five SVG files, render each onto a PdfDevice, then close device to
//       produce PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render,
//       and dispose the output device after writing the local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Ensure a fifth SVG file exists for the demo
        const string extraSvgPath = "extra.svg";
        if (!File.Exists(extraSvgPath))
        {
            File.WriteAllText(extraSvgPath,
                "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"></svg>");
        }

        // Load the five SVG documents
        using (SVGDocument doc1 = new SVGDocument("input.svg"))
        using (SVGDocument doc2 = new SVGDocument("shapes.svg"))
        using (SVGDocument doc3 = new SVGDocument("text.svg"))
        using (SVGDocument doc4 = new SVGDocument("input.svgz"))
        using (SVGDocument doc5 = new SVGDocument(extraSvgPath))
        {
            // Initialize the renderer
            using (SvgRenderer renderer = new SvgRenderer())
            {
                // Create a PDF device that writes to "merged.pdf"
                using (PdfDevice device = new PdfDevice("merged.pdf"))
                {
                    // Render all documents; each becomes a separate PDF page
                    renderer.Render(device, doc1, doc2, doc3, doc4, doc5);
                }
            }
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
