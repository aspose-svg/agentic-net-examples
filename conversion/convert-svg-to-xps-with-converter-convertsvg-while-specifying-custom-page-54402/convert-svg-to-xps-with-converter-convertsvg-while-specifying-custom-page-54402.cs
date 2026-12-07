// Task: Convert SVG to XPS with Converter.ConvertSVG while specifying custom page dimensions in
//       XpsSaveOptions; save the resulting artifact to a local file.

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
        // Path to the source SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Desired output XPS file name
        const string outputFile = "output.xps";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create XPS save options
            XpsSaveOptions options = new XpsSaveOptions();

            // Set custom page dimensions (e.g., 800x600 points)
            // PageSetup.AnyPage allows configuring a generic page size for the output
            options.PageSetup.AnyPage = new Page(new Size(800, 600));

            // Perform the conversion
            Converter.ConvertSVG(document, options, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
