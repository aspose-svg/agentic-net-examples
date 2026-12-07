// Task: Convert SVG to XPS applying one‑inch margins via XpsSaveOptions to influence final layout; save the
//       resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load the source SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create XPS save options
            XpsSaveOptions saveOptions = new XpsSaveOptions();

            // Apply one‑inch margins on all sides (96 pixels per inch)
            saveOptions.PageSetup.AnyPage = new Page(new Margin(96, 96, 96, 96));

            // Convert the SVG document to XPS with the specified options
            Converter.ConvertSVG(document, saveOptions, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
