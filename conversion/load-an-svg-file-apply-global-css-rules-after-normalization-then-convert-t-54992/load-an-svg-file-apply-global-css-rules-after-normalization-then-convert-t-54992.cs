// Task: Load an SVG file, apply global CSS rules after normalization then convert to PDF using
//       PdfSaveOptions, and save the PDF.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a <style> element with global CSS rules
            var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            // Example rule: fill all rectangles with red
            style.TextContent = "rect { fill: red; }";

            // Append the style element to the root <svg> element
            document.RootElement.AppendChild(style);

            // Prepare PDF save options
            var pdfOptions = new PdfSaveOptions();

            // Convert the modified SVG to PDF
            Converter.ConvertSVG(document, pdfOptions, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }
}
