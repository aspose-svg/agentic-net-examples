// Task: Load an SVG, configure page dimensions in XpsRenderingOptions.PageSetup, create an XpsDevice with
//       these options, call SVGDocument.RenderTo(device), and save XPS.

using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Load the SVG document from the input file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create rendering options for XPS output
            XpsRenderingOptions xpsOptions = new XpsRenderingOptions();

            // Configure page size and margins (example: 600x400 with 10‑unit margins)
            xpsOptions.PageSetup.AnyPage = new Page(
                new Size(600, 400),
                new Margin(10, 10, 10, 10));

            // Create an XPS rendering device with the options and output file name
            using (IDevice device = new XpsDevice(xpsOptions, "output.xps"))
            {
                // Render the SVG document to the XPS device
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.xps");
    }
}
