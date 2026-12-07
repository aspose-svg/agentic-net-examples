// Task: Convert SVG to XPS with half‑inch margins set in XpsSaveOptions before rendering the document; save
//       the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the source SVG file (present in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create XPS save options
            XpsSaveOptions saveOptions = new XpsSaveOptions();

            // Configure half‑inch margins (0.5 inches) on the first page.
            // Assuming 96 DPI, half‑inch equals 48 pixels.
            saveOptions.PageSetup.FirstPage = new Page(new Margin(48, 48, 48, 48));

            // Convert the SVG document to XPS using the configured options
            Converter.ConvertSVG(document, saveOptions, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
