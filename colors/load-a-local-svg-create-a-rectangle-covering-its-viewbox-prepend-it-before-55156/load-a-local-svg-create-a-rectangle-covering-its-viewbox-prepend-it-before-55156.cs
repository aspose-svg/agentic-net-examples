// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #6a5acd using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Preserve reference to the original first child (if any)
            var originalFirst = svgRoot.FirstChild;

            // Create a <style> element with an internal CSS rule
            const string svgNs = "http://www.w3.org/2000/svg";
            var style = (SVGStyleElement)document.CreateElementNS(svgNs, "style");
            style.TextContent = "#bgRect { fill: #6a5acd; }";

            // Insert the style element as the very first child
            svgRoot.InsertBefore(style, originalFirst);

            // Create a <rect> element that will serve as the background
            var rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.Id = "bgRect";
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");

            // Insert the rectangle just after the style element (before other content)
            svgRoot.InsertBefore(rect, originalFirst);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
