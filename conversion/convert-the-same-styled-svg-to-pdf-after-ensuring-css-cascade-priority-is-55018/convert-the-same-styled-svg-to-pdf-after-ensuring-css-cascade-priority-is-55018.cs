// Task: Convert the same styled SVG to PDF after ensuring CSS cascade priority is correctly applied; save
//       the resulting artifact to a local file.

// Program.cs
// Converts a styled SVG to PDF, ensuring the CSS cascade is respected during conversion.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG file that contains CSS styles, presentation attributes, etc.
        // The Converter respects the CSS cascade (inline > CSS > presentation attributes).
        using var document = new SVGDocument("input.svg");

        // Create PDF save options. No special settings are required for CSS processing;
        // the conversion engine automatically applies the correct cascade order.
        var pdfOptions = new PdfSaveOptions();

        // Convert the SVG document to PDF and save the result.
        Converter.ConvertSVG(document, pdfOptions, "output.pdf");

        Console.WriteLine("Saved output.pdf");
    }
}
