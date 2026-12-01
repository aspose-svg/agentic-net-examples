// Task: Create a PdfDevice, load three SVG files as SVGDocument instances, render each as a new page, and
//       close device; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render,
//       and dispose the output device after writing the local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Input SVG file names (present in the working directory)
        string[] svgFiles = { "input.svg", "shapes.svg", "text.svg" };

        // Merge the three SVG documents into a single PDF, each on its own page
        using (var renderer = new SvgRenderer())
        using (var device = new PdfDevice("merged.pdf"))
        using (var doc1 = new SVGDocument(svgFiles[0]))
        using (var doc2 = new SVGDocument(svgFiles[1]))
        using (var doc3 = new SVGDocument(svgFiles[2]))
        {
            renderer.Render(device, doc1, doc2, doc3);
        }

        Console.WriteLine("Saved merged.pdf");
    }
}
