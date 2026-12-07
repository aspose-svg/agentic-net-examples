// Task: Render an edited SVG document to XPS format using the rendering API and save the XPS file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // Load the SVG file that has been edited beforehand.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create rendering options for XPS output (default page size is used here).
            XpsRenderingOptions xpsOptions = new XpsRenderingOptions();

            // Initialize the XPS rendering device with the options and the output file name.
            using (IDevice device = new XpsDevice(xpsOptions, "output.xps"))
            {
                // Render the SVG document to the XPS device.
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.xps");
    }
}
