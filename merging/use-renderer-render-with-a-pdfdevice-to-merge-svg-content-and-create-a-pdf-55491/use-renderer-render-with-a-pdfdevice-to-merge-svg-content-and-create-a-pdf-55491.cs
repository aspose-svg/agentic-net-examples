// Task: Use Renderer.Render with a PdfDevice to merge SVG content and create a PDF that maintains searchable
//       text layers; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render,
//       and dispose the output device after writing the local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Input SVG files to be merged. All paths are relative to the working directory.
        const string file1 = "input.svg";
        const string file2 = "shapes.svg";
        const string file3 = "text.svg";
        const string file4 = "input.svgz";

        // Output PDF file.
        const string outputPdf = "merged.pdf";

        // Load each SVG document, create the renderer and PDF device, then render all documents.
        using (SVGDocument doc1 = new SVGDocument(file1))
        using (SVGDocument doc2 = new SVGDocument(file2))
        using (SVGDocument doc3 = new SVGDocument(file3))
        using (SVGDocument doc4 = new SVGDocument(file4))
        using (SvgRenderer renderer = new SvgRenderer())
        using (PdfDevice device = new PdfDevice(outputPdf))
        {
            // Render each SVG document as a separate page in the PDF.
            renderer.Render(device, doc1, doc2, doc3, doc4);
        }

        Console.WriteLine($"Saved {outputPdf}");
    }
}
