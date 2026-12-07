// Task: Load a .svgz file, set rendering options PageSetup.Sizing to SizingType.Crop, render to PNG as
//       containcrop.png; configure the format-specific rendering options before conversion; save the
//       resulting artifact to a local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVGZ file (compressed SVG) and output PNG file names
        const string inputFile = "input.svgz";
        const string outputFile = "containcrop.png";

        // Load the compressed SVG document
        using SVGDocument document = new SVGDocument(inputFile);

        // Create image rendering options for PNG output
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

        // Configure page setup: use Crop sizing to trim the output to the SVG content
        options.PageSetup.Sizing = SizingType.Crop;

        // Create an image device that writes the rendered PNG to the output file
        using ImageDevice device = new ImageDevice(options, outputFile);

        // Render the SVG document to the PNG device
        document.RenderTo(device);

        Console.WriteLine($"Saved {outputFile}");
    }
}
