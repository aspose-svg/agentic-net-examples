// Task: Render SVG to WebP via ImageDevice, configuring ImageSaveOptions.Format to ImageFormat.Webp before
//       rendering; save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Desired output file name
        const string outputFile = "output.webp";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create ImageSaveOptions and set the format to WebP
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Webp);

            // Create an ImageDevice with the options and output file path
            using (IDevice device = new ImageDevice(saveOptions, outputFile))
            {
                // Render the SVG to the WebP image
                document.RenderTo(device);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
