// Task: Load a .svgz file with SVGDocument and render it directly to JPG, saving as output.jpg.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (SVGDocument document = new SVGDocument("input.svgz"))
        {
            // Set rendering options for JPEG output
            var renderOptions = new ImageRenderingOptions(ImageFormat.Jpeg);
            renderOptions.BackgroundColor = System.Drawing.Color.White; // JPEG does not support transparency

            // Create a JPEG image device with the specified options
            using (ImageDevice device = new ImageDevice(renderOptions, "output.jpg"))
            {
                // Render the SVGZ document to the JPEG device
                using (SvgRenderer renderer = new SvgRenderer())
                {
                    renderer.Render(device, document);
                }
            }
        }

        Console.WriteLine("Saved output.jpg");
    }
}
