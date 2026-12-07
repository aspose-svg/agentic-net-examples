// Task: Render a compressed SVGZ document directly to a TIFF image using the rendering API; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ document
        using (SVGDocument document = new SVGDocument("input.svgz"))
        {
            // Configure rendering options for TIFF output
            ImageRenderingOptions options = new ImageRenderingOptions(ImageFormat.Tiff);

            // Create an image device with the specified options and output file name
            using (IDevice device = new ImageDevice(options, "output.tiff"))
            {
                // Render the SVG document to the TIFF image
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.tiff");
    }
}
