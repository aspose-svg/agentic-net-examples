// Task: Load an SVG, set XpsRenderingOptions.BackgroundColor, create an XpsDevice with these options, call
//       SVGDocument.RenderTo(device), and save XPS.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;
using System.Drawing; // for Color

class Program
{
    static void Main()
    {
        // Load the SVG document from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Configure XPS rendering options and set a background color
            XpsRenderingOptions options = new XpsRenderingOptions();
            options.BackgroundColor = Color.Gray;

            // Create an XPS device with the options and specify the output file name
            using (IDevice device = new XpsDevice(options, "output.xps"))
            {
                // Render the SVG document to the XPS device
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.xps");
    }
}
