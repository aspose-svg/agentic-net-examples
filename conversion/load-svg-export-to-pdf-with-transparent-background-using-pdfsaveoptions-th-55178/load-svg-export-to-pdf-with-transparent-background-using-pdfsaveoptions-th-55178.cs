// Task: Load SVG, export to PDF with transparent background using PdfSaveOptions, then save the PDF.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Configure PDF save options with a transparent background
            PdfSaveOptions options = new PdfSaveOptions
            {
                BackgroundColor = Color.Transparent
            };

            // Convert the SVG to PDF and save the result
            Converter.ConvertSVG(document, options, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }
}
