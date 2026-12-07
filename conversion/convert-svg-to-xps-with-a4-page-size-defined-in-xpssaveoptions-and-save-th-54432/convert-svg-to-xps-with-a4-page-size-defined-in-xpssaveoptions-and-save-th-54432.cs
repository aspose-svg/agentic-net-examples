// Task: Convert SVG to XPS with A4 page size defined in XpsSaveOptions and save the document.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the source SVG file (must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create XPS save options
            XpsSaveOptions saveOptions = new XpsSaveOptions();

            // Define A4 page size (8.27 x 11.69 inches) at 96 DPI → 794 x 1123 pixels
            // The PageSetup.AnyPage property holds the page definition for all pages.
            saveOptions.PageSetup.AnyPage = new Page(new Size(794, 1123));

            // Optional: set a background colour (e.g., white)
            // saveOptions.BackgroundColor = System.Drawing.Color.White;

            // Convert the SVG document to XPS using the configured options
            Converter.ConvertSVG(document, saveOptions, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
