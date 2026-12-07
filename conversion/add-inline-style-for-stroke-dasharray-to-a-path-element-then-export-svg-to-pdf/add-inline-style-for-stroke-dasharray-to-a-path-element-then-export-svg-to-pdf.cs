// Task: Add inline style for stroke-dasharray to a path element, then export SVG to PDF.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the existing SVG file.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Build a new <path> element.
            var pathBuilder = new SVGPathElementBuilder()
                // Define a simple line path.
                .D(pb =>
                {
                    pb.M(10, 10);   // Move to (10,10)
                    pb.L(200, 10);  // Line to (200,10)
                })
                // Add an inline style that includes stroke‑dasharray.
                .Style("stroke: black; stroke-width: 2; stroke-dasharray: 5,5;");

            // Create the element inside the document.
            SVGPathElement pathElement = pathBuilder.Build(document);

            // Append the new path to the root <svg> element.
            document.RootElement.AppendChild(pathElement);

            // Prepare PDF save options (optional background color).
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Convert the modified SVG to PDF.
            Converter.ConvertSVG(document, pdfOptions, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }
}
