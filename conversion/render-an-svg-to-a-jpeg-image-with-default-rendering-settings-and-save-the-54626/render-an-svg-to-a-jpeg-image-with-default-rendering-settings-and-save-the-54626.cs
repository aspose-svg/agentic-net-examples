// Task: Render an SVG to a JPEG image with default rendering settings and save the JPEG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string svgPath = "input.svg";

        // Output JPEG file
        const string outputPath = "output.jpg";

        // Load the SVG document
        using SVGDocument document = new SVGDocument(svgPath);

        // Create a renderer for SVG documents
        using SvgRenderer renderer = new SvgRenderer();

        // Prepare rendering options with JPEG format (other settings stay default)
        ImageRenderingOptions renderOptions = new ImageRenderingOptions(ImageFormat.Jpeg);

        // Create an image device that writes the rendered bitmap to a file
        using ImageDevice device = new ImageDevice(renderOptions, outputPath);

        // Render the SVG document to the JPEG image
        renderer.Render(device, document);

        Console.WriteLine($"Saved {outputPath}");
    }
}
