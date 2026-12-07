// Task: Load SVG and produce BMP output using ImageSaveOptions initialized with ImageFormat.Bmp, saving the
//       bitmap file locally.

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
        string inputPath = "input.svg";
        // Path for the BMP output file
        string outputPath = "output.bmp";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create ImageSaveOptions with BMP format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Bmp);

            // Create an ImageDevice that uses the save options and writes to the output file
            using (IDevice device = new ImageDevice(saveOptions, outputPath))
            {
                // Render the SVG to the BMP image
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.bmp");
    }
}
