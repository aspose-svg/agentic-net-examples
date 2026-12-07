// Task: Load a .svgz file, apply SizingType.Contain with custom margins 2mm and render to PNG as
//       containmargin2mm.png; configure the format-specific rendering options before conversion; save the
//       resulting artifact to a local file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Path to the compressed SVGZ source file (present in the working directory)
        const string sourcePath = "input.svgz";

        // Path for the rendered PNG output
        const string outputPath = "containmargin2mm.png";

        // Load the SVGZ document
        using SVGDocument document = new SVGDocument(sourcePath);

        // Configure rendering options
        ImageRenderingOptions renderOptions = new ImageRenderingOptions();

        // Define page size (example: 2000x2500 pixels)
        var pageSize = new Size(2000, 2500);

        // Convert 2 mm to pixels (96 dpi) and round to integer values required by Margin
        int marginPx = (int)Math.Round(2.0 * 96.0 / 25.4);

        // Apply margins of 2 mm on all sides
        var pageMargins = new Margin(marginPx, marginPx, marginPx, marginPx);

        // Assign page size and margins
        renderOptions.PageSetup.AnyPage = new Page(pageSize, pageMargins);

        // Apply the Contain sizing flag – content scales to fit the page while preserving aspect ratio
        renderOptions.PageSetup.Sizing = SizingType.Contain;

        // Explicitly set the output image format to PNG
        renderOptions.Format = ImageFormat.Png;

        // Create an image device that writes the rendered PNG to the specified file
        using ImageDevice device = new ImageDevice(renderOptions, outputPath);

        // Render the SVGZ document to the PNG device
        document.RenderTo(device);

        // Inform the user
        Console.WriteLine($"Saved {outputPath}");
    }
}
