// Task: Use SvgRenderer to merge SVG documents and export the combined vector output directly to XPS format;
//       load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and dispose the
//       output device after writing the local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Input SVG files to be merged (relative to the working directory)
        string[] inputFiles = { "input.svg", "shapes.svg", "text.svg", "input.svgz" };

        // Load each SVG file into an SVGDocument instance
        using (SVGDocument doc1 = new SVGDocument(inputFiles[0]))
        using (SVGDocument doc2 = new SVGDocument(inputFiles[1]))
        using (SVGDocument doc3 = new SVGDocument(inputFiles[2]))
        using (SVGDocument doc4 = new SVGDocument(inputFiles[3]))
        {
            // Create the renderer that can handle multiple SVGDocument sources
            using (SvgRenderer renderer = new SvgRenderer())
            {
                // Create an XPS device that writes the merged output to a file
                using (XpsDevice device = new XpsDevice("merged.xps"))
                {
                    // Render all SVG documents into the single XPS output
                    renderer.Render(device, doc1, doc2, doc3, doc4);
                }
            }
        }

        Console.WriteLine("Saved merged.xps");
    }
}
