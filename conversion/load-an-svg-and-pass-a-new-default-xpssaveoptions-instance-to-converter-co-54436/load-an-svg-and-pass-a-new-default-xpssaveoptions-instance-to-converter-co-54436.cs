// Task: Load an SVG and pass a new default XpsSaveOptions instance to Converter.ConvertSVG to write a local
//       XPS file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG document from the local file "input.svg"
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a default XpsSaveOptions instance
            XpsSaveOptions options = new XpsSaveOptions();

            // Convert the SVG to XPS and save as "output.xps"
            Converter.ConvertSVG(document, options, "output.xps");
        }

        // Inform the user that the file has been saved
        Console.WriteLine("Saved output.xps");
    }
}
