// Task: Convert SVG to XPS by supplying XpsSaveOptions with default values to explicitly control conversion;
//       save the resulting artifact to a local file.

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
            // Create XPS save options with default settings.
            XpsSaveOptions options = new XpsSaveOptions();

            // Convert the SVG document to XPS format.
            Converter.ConvertSVG(document, options, "output.xps");
        }

        // Inform the user about the generated file.
        Console.WriteLine("Saved output.xps");
    }
}
