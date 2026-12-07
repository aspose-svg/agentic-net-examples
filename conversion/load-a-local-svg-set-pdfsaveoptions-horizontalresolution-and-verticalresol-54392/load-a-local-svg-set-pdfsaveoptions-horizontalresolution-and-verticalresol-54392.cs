// Task: Load a local SVG, set PdfSaveOptions.HorizontalResolution and VerticalResolution for internal filter
//       images, and convert to PDF with Converter.ConvertSVG; save the resulting artifact to a local file.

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
            // Create PDF save options and set internal filter image resolutions
            PdfSaveOptions options = new PdfSaveOptions();
            options.HorizontalResolution = 300; // DPI for horizontal resolution
            options.VerticalResolution = 300;   // DPI for vertical resolution

            // Convert the SVG document to PDF and save the result
            Converter.ConvertSVG(document, options, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }
}
