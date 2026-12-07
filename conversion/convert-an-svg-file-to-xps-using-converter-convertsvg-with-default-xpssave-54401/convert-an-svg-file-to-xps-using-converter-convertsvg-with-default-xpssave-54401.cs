// Task: Convert an SVG file to XPS using Converter.ConvertSVG with default XpsSaveOptions and save output.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG document from the relative file "input.svg"
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create default XPS save options
            XpsSaveOptions options = new XpsSaveOptions();

            // Convert the SVG to XPS and save as "output.xps"
            Converter.ConvertSVG(document, options, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
