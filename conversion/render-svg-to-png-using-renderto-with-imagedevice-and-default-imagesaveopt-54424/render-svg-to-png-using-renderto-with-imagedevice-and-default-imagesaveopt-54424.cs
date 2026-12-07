// Task: Render SVG to PNG using RenderTo with ImageDevice and default ImageSaveOptions, then save the file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create default ImageSaveOptions (PNG is the default format)
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Create an ImageDevice with the save options and specify the output PNG file
            using (IDevice device = new ImageDevice(saveOptions, "output.png"))
            {
                // Render the SVG document to the PNG image
                document.RenderTo(device);
            }
        }

        Console.WriteLine("Saved output.png");
    }
}
