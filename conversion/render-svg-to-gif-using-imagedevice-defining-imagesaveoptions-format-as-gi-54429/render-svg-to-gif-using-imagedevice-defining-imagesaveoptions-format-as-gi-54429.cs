// Task: Render SVG to GIF using ImageDevice, defining ImageSaveOptions.Format as GIF before saving the
//       result.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";
        // Output GIF file
        const string outputPath = "output.gif";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create ImageSaveOptions and explicitly set the format to GIF
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Gif);
            saveOptions.Format = ImageFormat.Gif; // explicit per requirement

            // Create an ImageDevice with the save options and output file name
            using (ImageDevice device = new ImageDevice(saveOptions, outputPath))
            {
                // Render the SVG document to the GIF image device
                document.RenderTo(device);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
