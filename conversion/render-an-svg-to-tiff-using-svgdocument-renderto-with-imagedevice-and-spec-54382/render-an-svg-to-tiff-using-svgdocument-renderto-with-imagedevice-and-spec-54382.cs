// Task: Render an SVG to TIFF using SVGDocument.RenderTo with ImageDevice and specify DPI; save the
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

        // Output TIFF file
        const string outputFile = "output.tiff";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create rendering options for TIFF and set the desired DPI (e.g., 300)
            var renderOptions = new ImageRenderingOptions(ImageFormat.Tiff);
            renderOptions.HorizontalResolution = 300; // DPI horizontally
            renderOptions.VerticalResolution = 300;   // DPI vertically

            // Create an ImageDevice that writes the rendered image to a file
            using (IDevice device = new ImageDevice(renderOptions, outputFile))
            {
                // Render the SVG to the TIFF image using RenderTo
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.tiff");
    }
}
