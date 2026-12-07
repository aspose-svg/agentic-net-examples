// Task: Load a .svgz file, apply SizingType.Contain and render to PNG as contain.png; configure the format-
//       specific rendering options before conversion; save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file.
        using SVGDocument document = new SVGDocument("input.svgz");

        // Prepare image save options (PNG is the default format).
        ImageSaveOptions options = new ImageSaveOptions();

        // Configure page size and apply the Contain sizing flag.
        options.PageSetup.AnyPage = new Page(new Size(2000, 2500));
        options.PageSetup.Sizing = SizingType.Contain;

        // Convert the SVGZ to PNG using the configured options.
        Converter.ConvertSVG(document, options, "contain.png");

        Console.WriteLine("Saved contain.png");
    }
}
