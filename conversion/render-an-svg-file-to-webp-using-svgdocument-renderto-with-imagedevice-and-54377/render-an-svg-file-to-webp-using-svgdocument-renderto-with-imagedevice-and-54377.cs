// Task: Render an SVG file to WebP using SVGDocument.RenderTo with ImageDevice and set resolution; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output WebP file
        const string outputFile = "output.webp";

        // Configure rendering options: WebP format and 300 dpi resolution
        var renderOptions = new ImageRenderingOptions();
        renderOptions.Format = ImageFormat.Webp;
        renderOptions.HorizontalResolution = 300; // implicit conversion to Resolution
        renderOptions.VerticalResolution = 300;

        // Create an ImageDevice that writes the rendered image to the output file
        using (IDevice device = new ImageDevice(renderOptions, outputFile))
        {
            // Load the SVG document
            using (SVGDocument document = new SVGDocument(inputFile))
            {
                // Render the SVG to the device (WebP image)
                document.RenderTo(device);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
