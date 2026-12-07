// Task: Convert SVG to XPS using Converter.ConvertSVG and set custom margin values in XpsSaveOptions; save
//       the resulting artifact to a local file.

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

            // Configure custom margins (left, top, right, bottom) in points
            // Create a Page object, set its Margin, and assign it to the options
            Page page = new Page
            {
                // Margin constructor: left, top, right, bottom (units are points)
                Margin = new Margin(20, 30, 20, 30)
            };
            saveOptions.PageSetup.AnyPage = page;

            // Perform the conversion
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
