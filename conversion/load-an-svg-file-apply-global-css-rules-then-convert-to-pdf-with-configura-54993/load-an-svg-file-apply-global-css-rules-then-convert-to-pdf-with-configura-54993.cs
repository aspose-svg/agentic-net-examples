// Task: Load an SVG file, apply global CSS rules, then convert to PDF with configurable save options, and
//       save the PDF.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG file.
        using (var document = new SVGDocument("input.svg"))
        {
            // Create a <style> element with global CSS rules.
            var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            style.TextContent = "rect { fill: red; }"; // example rule
            document.RootElement.AppendChild(style);

            // Configure PDF save options (e.g., set background color).
            var pdfOptions = new PdfSaveOptions
            {
                BackgroundColor = Color.White
            };

            // Convert the modified SVG to PDF.
            Converter.ConvertSVG(document, pdfOptions, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }
}
