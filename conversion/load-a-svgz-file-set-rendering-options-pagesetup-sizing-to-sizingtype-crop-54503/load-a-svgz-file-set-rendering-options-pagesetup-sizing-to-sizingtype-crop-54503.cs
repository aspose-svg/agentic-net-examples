// Task: Load a .svgz file, set rendering options PageSetup.Sizing to SizingType.Crop and render to PNG as
//       cropped.png; configure the format-specific rendering options before conversion; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVGZ file (compressed SVG)
        const string inputFile = "input.svgz";
        // Output PNG file with cropped page size
        const string outputFile = "cropped.png";

        // Load the SVGZ document
        using SVGDocument document = new SVGDocument(inputFile);

        // Create image save options for PNG format
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
        // Configure page setup to crop the output to the SVG content size
        options.PageSetup.Sizing = SizingType.Crop;

        // Create an image device with the options and output path
        using ImageDevice device = new ImageDevice(options, outputFile);

        // Render the SVG document to the device (produces the PNG file)
        document.RenderTo(device);

        Console.WriteLine("Saved cropped.png");
    }
}
