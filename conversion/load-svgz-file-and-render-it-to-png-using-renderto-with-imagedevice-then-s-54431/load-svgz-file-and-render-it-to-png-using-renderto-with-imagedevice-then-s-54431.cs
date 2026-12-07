// Task: Load SVGZ file and render it to PNG using RenderTo with ImageDevice, then save the image.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (SVGDocument document = new SVGDocument("input.svgz"))
        {
            // Create an ImageDevice with default rendering options and specify the PNG output file
            using (IDevice device = new ImageDevice(new ImageRenderingOptions(), "output.png"))
            {
                // Render the SVG document to the image device
                document.RenderTo(device);
            }
        }

        // Inform the user that the image has been saved
        Console.WriteLine("Saved output.png");
    }
}
