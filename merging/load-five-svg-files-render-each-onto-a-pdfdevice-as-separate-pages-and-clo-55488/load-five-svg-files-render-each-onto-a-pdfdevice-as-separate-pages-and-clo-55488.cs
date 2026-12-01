// Task: Load five SVG files, render each onto a PdfDevice as separate pages, and close device to finalize
//       PDF; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and
//       dispose the output device after writing the local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Create a simple extra SVG file if it does not exist.
        const string extraFile = "extra.svg";
        if (!File.Exists(extraFile))
        {
            File.WriteAllText(
                extraFile,
                @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""blue""/></svg>");
        }

        // Paths to the five SVG sources.
        string[] svgFiles = { "input.svg", "shapes.svg", "text.svg", "input.svgz", extraFile };

        // Load each SVG document, create the renderer and PDF device, then render all documents.
        using (var doc1 = new SVGDocument(svgFiles[0]))
        using (var doc2 = new SVGDocument(svgFiles[1]))
        using (var doc3 = new SVGDocument(svgFiles[2]))
        using (var doc4 = new SVGDocument(svgFiles[3]))
        using (var doc5 = new SVGDocument(svgFiles[4]))
        using (var renderer = new SvgRenderer())
        using (var device = new PdfDevice("merged.pdf"))
        {
            // Each SVG is rendered onto a separate PDF page.
            renderer.Render(device, doc1, doc2, doc3, doc4, doc5);
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
