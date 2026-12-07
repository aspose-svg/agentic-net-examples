// Task: Load an SVG and convert it to XPS using SVGDocument.RenderTo with XpsDevice; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Load the SVG document from a relative file path
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create an XPS rendering device that writes to the specified output file
            using (IDevice device = new XpsDevice("output.xps"))
            {
                // Render the SVG document to the XPS device
                document.RenderTo(device);
            }
        }

        // Inform the user that the conversion succeeded
        Console.WriteLine("Saved output.xps");
    }
}
