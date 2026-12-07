// Task: load five distinct SVG documents as SVGDocument instances, render each onto a PdfDevice, and
//       finalize the PDF output; load each file as an SVGDocument, pass the documents together to
//       SvgRenderer.Render, and dispose the output device after writing the local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Ensure extra SVG files exist for the demo.
        const string extraSvgPath = "extra.svg";
        if (!File.Exists(extraSvgPath))
        {
            File.WriteAllText(extraSvgPath,
                @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100"">" +
                @"<rect width=""100"" height=""100"" fill=""blue""/></svg>");
        }

        const string extraSvgPath2 = "extra2.svg";
        if (!File.Exists(extraSvgPath2))
        {
            File.WriteAllText(extraSvgPath2,
                @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100"">" +
                @"<circle cx=""50"" cy=""50"" r=""40"" fill=""red""/></svg>");
        }

        // Load five distinct SVG documents.
        using (SVGDocument doc1 = new SVGDocument("input.svg"))
        using (SVGDocument doc2 = new SVGDocument("shapes.svg"))
        using (SVGDocument doc3 = new SVGDocument("text.svg"))
        using (SVGDocument doc4 = new SVGDocument(extraSvgPath))
        using (SVGDocument doc5 = new SVGDocument(extraSvgPath2))
        // Create the renderer.
        using (SvgRenderer renderer = new SvgRenderer())
        // Create the PDF device that writes to the output file.
        using (PdfDevice device = new PdfDevice("merged.pdf"))
        {
            // Render all SVG documents; each appears on a separate PDF page.
            renderer.Render(device, doc1, doc2, doc3, doc4, doc5);
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
