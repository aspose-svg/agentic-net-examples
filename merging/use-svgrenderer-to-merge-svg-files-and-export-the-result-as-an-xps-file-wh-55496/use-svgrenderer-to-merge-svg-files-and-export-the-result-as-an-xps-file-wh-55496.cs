// Task: Use SvgRenderer to merge SVG files and export the result as an XPS file while preserving vector
//       quality; load each file as an SVGDocument, pass the documents together to SvgRenderer.Render, and
//       dispose the output device after writing the local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Load the SVG files that will be merged.
        // The files are expected to be present in the working directory.
        using (SVGDocument doc1 = new SVGDocument("input.svg"))
        using (SVGDocument doc2 = new SVGDocument("shapes.svg"))
        using (SVGDocument doc3 = new SVGDocument("text.svg"))
        {
            // Create the renderer that can handle SVGDocument sources.
            using (SvgRenderer renderer = new SvgRenderer())
            // Create an XPS device that writes the merged result to a file.
            using (XpsDevice device = new XpsDevice("merged_output.xps"))
            {
                // Render all SVG documents into the same XPS device.
                // The overload accepts a params array of SVGDocument objects.
                renderer.Render(device, doc1, doc2, doc3);
            }
        }

        Console.WriteLine("Saved merged_output.xps");
    }
}
