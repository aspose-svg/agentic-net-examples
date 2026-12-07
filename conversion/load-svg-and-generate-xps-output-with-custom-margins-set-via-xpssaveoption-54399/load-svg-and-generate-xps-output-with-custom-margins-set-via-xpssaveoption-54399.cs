// Task: Load SVG and generate XPS output with custom margins set via XpsSaveOptions prior to saving.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputPath = "input.svg";

        // Path for the generated XPS file
        const string outputPath = "output.xps";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create XPS save options
            XpsSaveOptions saveOptions = new XpsSaveOptions();

            // Configure custom page size and margins via PageSetup
            // Example: 800x600 page with 20‑pixel margins on all sides
            Page page = new Page(new Size(800, 600));
            page.Margin = new Margin(20, 20, 20, 20); // left, top, right, bottom
            saveOptions.PageSetup.AnyPage = page;

            // Convert the SVG to XPS using the configured options
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
