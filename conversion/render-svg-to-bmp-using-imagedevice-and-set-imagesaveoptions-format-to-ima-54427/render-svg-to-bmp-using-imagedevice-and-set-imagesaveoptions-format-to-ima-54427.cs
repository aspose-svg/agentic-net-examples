// Task: Render SVG to BMP using ImageDevice and set ImageSaveOptions.Format to ImageFormat.Bmp before saving
//       the image.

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
        // Desired output BMP file name
        const string outputPath = "output.bmp";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create ImageSaveOptions, set the format to BMP
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Bmp);
            // Alternatively, you could use the default constructor and then:
            // saveOptions.Format = ImageFormat.Bmp;

            // Create an ImageDevice with the save options and output file name
            using (IDevice device = new ImageDevice(saveOptions, outputPath))
            {
                // Render the SVG document to the BMP image
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.bmp");
    }
}
