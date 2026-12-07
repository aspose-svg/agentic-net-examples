// Task: Convert SVG to XPS via Converter.ConvertSVG, defining a background color in XpsSaveOptions before
//       saving.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output XPS file
        const string outputFile = "output.xps";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Configure XPS save options and set a background color
            XpsSaveOptions saveOptions = new XpsSaveOptions();
            saveOptions.BackgroundColor = Color.Gray; // background for every page

            // Convert the SVG to XPS using the Converter facade
            Converter.ConvertSVG(document, saveOptions, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
