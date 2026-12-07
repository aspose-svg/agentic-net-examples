// Task: Load a local SVG, set output dimensions through ImageSaveOptions.PageSetup.AnyPage, and convert to
//       PNG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Path for the generated PNG image
        const string outputFile = "output.png";

        // Load the SVG document
        using var document = new SVGDocument(inputFile);

        // Create image save options – PNG is the default format
        var options = new ImageSaveOptions();

        // Configure the output page size via PageSetup.AnyPage
        options.PageSetup.AnyPage = new Page(new Size(800, 600));

        // Convert the SVG to PNG using the configured options
        Converter.ConvertSVG(document, options, outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
