// Task: Resize an SVG during conversion to XPS by setting page dimensions in XpsSaveOptions; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load the source SVG file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create XPS save options
            XpsSaveOptions options = new XpsSaveOptions();

            // Set the output page size (e.g., 800 × 600 units)
            options.PageSetup.FirstPage = new Page(new Size(800, 600));

            // Convert the SVG to XPS using the configured options
            Converter.ConvertSVG(document, options, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
