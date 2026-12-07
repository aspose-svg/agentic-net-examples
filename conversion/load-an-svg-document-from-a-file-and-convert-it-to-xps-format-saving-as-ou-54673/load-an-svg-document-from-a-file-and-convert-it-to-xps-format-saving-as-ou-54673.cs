// Task: Load an SVG document from a file and convert it to XPS format, saving as output.xps.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG document from the file "input.svg"
        using var document = new SVGDocument("input.svg");

        // Create default XPS save options
        var options = new XpsSaveOptions();

        // Convert the SVG document to XPS and save as "output.xps"
        Converter.ConvertSVG(document, options, "output.xps");

        // Inform the user that the file has been saved
        Console.WriteLine("Saved output.xps");
    }
}
