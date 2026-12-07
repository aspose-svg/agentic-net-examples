// Task: Render SVG to TIFF with ImageDevice, applying custom compression via ImageSaveOptions for the final
//       file; save the resulting artifact to a local file.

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
        // Path for the rendered TIFF output
        const string outputPath = "output.tiff";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Configure image save options: TIFF format with custom compression
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Tiff);
            // Example: no compression (you can choose other values from the Compression enum)
            saveOptions.Compression = Compression.None;

            // Create an ImageDevice that uses the save options and writes to the output file
            using (IDevice device = new ImageDevice(saveOptions, outputPath))
            {
                // Render the SVG document to the TIFF file
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.tiff");
    }
}
