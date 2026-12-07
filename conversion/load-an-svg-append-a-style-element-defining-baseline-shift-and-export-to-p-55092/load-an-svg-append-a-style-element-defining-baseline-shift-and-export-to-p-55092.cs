// Task: Load an SVG, append a <style> element defining baseline shift and export to PDF; first save the
//       outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a local
//       PDF file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Load the original SVG file.
        using (var document = new SVGDocument("input.svg"))
        {
            // Create a <style> element that defines a baseline‑shift rule.
            var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            style.TextContent = "tspan { baseline-shift: sub; }";

            // Append the style element to the root <svg> element.
            document.DocumentElement.AppendChild(style);

            // Save the document with text converted to paths (vectorized).
            var svgOptions = new SVGSaveOptions();
            svgOptions.VectorizeText = true;
            document.Save("outlined.svg", svgOptions);
            Console.WriteLine("Saved outlined.svg");
        }

        // Load the outlined SVG and convert it to PDF.
        using (var outlinedDoc = new SVGDocument("outlined.svg"))
        {
            var pdfOptions = new PdfSaveOptions();
            Converter.ConvertSVG(outlinedDoc, pdfOptions, "output.pdf");
            Console.WriteLine("Saved output.pdf");
        }
    }
}
