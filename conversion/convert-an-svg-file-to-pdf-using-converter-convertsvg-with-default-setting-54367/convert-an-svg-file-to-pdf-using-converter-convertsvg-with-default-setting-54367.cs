// Task: Convert an SVG file to PDF using Converter.ConvertSVG with default settings; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create default PDF save options
            PdfSaveOptions saveOptions = new PdfSaveOptions();

            // Convert the SVG document to PDF and save the result
            Converter.ConvertSVG(document, saveOptions, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }
}
