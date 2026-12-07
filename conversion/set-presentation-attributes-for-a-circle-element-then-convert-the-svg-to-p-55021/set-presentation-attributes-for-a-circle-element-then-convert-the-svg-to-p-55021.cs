// Task: Set presentation attributes for a circle element, then convert the SVG to PDF; save the resulting
//       artifact to a local file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string svgPath = "input.svg";
        // Output PDF file
        const string pdfPath = "output.pdf";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Find the first <circle> element
            SVGCircleElement circle = document.RootElement.QuerySelector("circle") as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("No <circle> element found in the SVG document.");

            // Set presentation attributes on the circle
            circle.SetAttribute("fill", "red");
            circle.SetAttribute("stroke", "blue");
            circle.SetAttribute("stroke-width", "3");

            // Prepare PDF save options (optional background color)
            PdfSaveOptions saveOptions = new PdfSaveOptions
            {
                BackgroundColor = Color.White
            };

            // Convert the SVG document to PDF
            Converter.ConvertSVG(document, saveOptions, pdfPath);
        }

        Console.WriteLine($"Saved {pdfPath}");
    }
}
