// Task: Render an SVG with detailed paths to a high‑resolution TIFF image for archival purposes; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using ImageFormat = Aspose.Svg.Rendering.Image.ImageFormat;

class Program
{
    static void Main()
    {
        // Input SVG file containing detailed paths
        const string inputFile = "input.svg";
        // Output high‑resolution TIFF file for archival
        const string outputFile = "output.tiff";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Configure rendering options: TIFF format and 600 dpi resolution
            var renderOptions = new ImageRenderingOptions(ImageFormat.Tiff)
            {
                HorizontalResolution = 600, // implicit conversion to Resolution
                VerticalResolution = 600
            };

            // Create an image device with the options and output file path
            using (IDevice device = new ImageDevice(renderOptions, outputFile))
            {
                // Render the SVG into the TIFF image
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.tiff");
    }
}
