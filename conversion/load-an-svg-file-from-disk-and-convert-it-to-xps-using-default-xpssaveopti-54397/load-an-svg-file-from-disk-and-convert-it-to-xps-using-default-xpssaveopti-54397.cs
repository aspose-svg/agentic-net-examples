// Task: Load an SVG file from disk and convert it to XPS using default XpsSaveOptions, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create default XPS save options.
            XpsSaveOptions options = new XpsSaveOptions();

            // Convert the SVG document to XPS and save the result.
            Converter.ConvertSVG(document, options, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
