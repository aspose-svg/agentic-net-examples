// Task: Load a compressed SVGZ file and convert it to XPS with Converter.ConvertSVG; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the compressed SVGZ file
        using (SVGDocument document = new SVGDocument("input.svgz"))
        {
            // Create default XPS save options
            XpsSaveOptions options = new XpsSaveOptions();

            // Convert the SVGZ document to XPS and save the result
            Converter.ConvertSVG(document, options, "output.xps");
        }

        Console.WriteLine("Saved output.xps");
    }
}
