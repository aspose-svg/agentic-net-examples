// Task: Load an SVG, configure margins in XpsRenderingOptions.PageSetup, construct an XpsDevice, call
//       SVGDocument.RenderTo(device), and save XPS.

using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Load the SVG document from a relative file path
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create XPS rendering options and set custom page size and margins
            XpsRenderingOptions xpsOptions = new XpsRenderingOptions();
            xpsOptions.PageSetup.AnyPage = new Page(
                new Size(500, 500),               // Page size (width, height) in pixels
                new Margin(10, 10, 10, 10)        // Left, Top, Right, Bottom margins
            );

            // Create an XPS device that writes to the output file using the options above
            using (IDevice device = new XpsDevice(xpsOptions, "output.xps"))
            {
                // Render the SVG document to the XPS device
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.xps");
    }
}
