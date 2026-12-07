// Task: Load a .svgz file, set PageSetup.AnyPage to custom dimensions 800x600, and render to PNG as
//       custom800x600.png; configure the format-specific rendering options before conversion; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using var document = new SVGDocument("input.svgz");

        // Create image save options and configure format‑specific settings
        var options = new ImageSaveOptions();
        options.Format = ImageFormat.Png;                     // Ensure PNG output
        options.PageSetup.AnyPage = new Page(new Size(800, 600)); // Custom page size 800×600

        // Convert and save the PNG image
        Converter.ConvertSVG(document, options, "custom800x600.png");

        Console.WriteLine("Saved custom800x600.png");
    }
}
