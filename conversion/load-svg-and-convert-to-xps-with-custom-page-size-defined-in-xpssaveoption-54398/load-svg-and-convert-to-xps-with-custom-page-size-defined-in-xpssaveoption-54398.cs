// Task: Load SVG and convert to XPS with custom page size defined in XpsSaveOptions before saving.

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
        // Load the SVG file from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create XPS save options.
            XpsSaveOptions saveOptions = new XpsSaveOptions();

            // Define a custom page size (e.g., 600 × 800 points).
            // The PageSetup object provides access to page configuration.
            saveOptions.PageSetup.FirstPage = new Page(new Size(600, 800));

            // Convert the SVG document to XPS using the configured options.
            Converter.ConvertSVG(document, saveOptions, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
