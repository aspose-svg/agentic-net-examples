// Task: Generate a TIFF file from an SVG using the rendering API and save the TIFF document.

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
            // Configure rendering options for TIFF output
            ImageRenderingOptions renderOptions = new ImageRenderingOptions(ImageFormat.Tiff);

            // Create an image device that writes the rendered bitmap to a file
            using (IDevice device = new ImageDevice(renderOptions, outputFile))
            {
                // Render the SVG document to the TIFF image
                document.RenderTo(device);
            }
        }

        // Inform the user that the file was created
        Console.WriteLine($"Saved {outputFile}");
    }
}
