// Task: Render SVG to JPEG using RenderTo with ImageDevice, specifying ImageSaveOptions.Format as
//       ImageFormat.Jpeg for output.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the rendered JPEG output
        const string outputPath = "output.jpg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create ImageSaveOptions and set the desired format (JPEG)
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Jpeg);

            // Create ImageRenderingOptions using the format from ImageSaveOptions
            ImageRenderingOptions renderingOptions = new ImageRenderingOptions(saveOptions.Format);

            // Create an ImageDevice that will write the JPEG file
            using (IDevice device = new ImageDevice(renderingOptions, outputPath))
            {
                // Render the SVG document to the JPEG device
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.jpg");
    }
}
