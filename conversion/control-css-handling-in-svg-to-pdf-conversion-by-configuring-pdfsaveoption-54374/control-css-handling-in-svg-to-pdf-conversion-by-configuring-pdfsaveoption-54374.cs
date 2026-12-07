// Task: Control CSS handling in SVG to PDF conversion by configuring PdfSaveOptions; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering; // for MediaType enum

class Program
{
    static void Main()
    {
        // Load the source SVG file (must exist in the working directory).
        using var document = new SVGDocument("input.svg");

        // Create PDF save options and configure CSS handling.
        var options = new PdfSaveOptions();

        // Set a CSS option (MediaType) on the save options.
        // This example sets the media type to process screen CSS rules.
        options.Css.MediaType = MediaType.Screen;

        // Convert the SVG document to PDF with the configured options.
        Converter.ConvertSVG(document, options, "output.pdf");

        Console.WriteLine("Saved output.pdf");
    }
}
