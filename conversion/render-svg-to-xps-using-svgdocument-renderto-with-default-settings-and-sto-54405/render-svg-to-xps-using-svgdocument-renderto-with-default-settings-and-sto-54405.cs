// Task: Render SVG to XPS using SVGDocument.RenderTo with default settings and store the resulting document.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Load the SVG document from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create an XPS rendering device with default options.
            using (IDevice device = new XpsDevice("output.xps"))
            {
                // Render the SVG document to the XPS device.
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.xps");
    }
}
