// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ff4500 using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";
        const string svgNs = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Preserve the original first child for correct insertion order
            var originalFirst = svgRoot.FirstChild;

            // Create <style> element with an internal CSS rule for the background rectangle
            var styleElem = (SVGStyleElement)document.CreateElementNS(svgNs, "style");
            styleElem.TextContent = "#bgRect { fill: #ff4500; }";
            svgRoot.InsertBefore(styleElem, originalFirst);

            // Create the background <rect> element covering the whole viewBox
            var backgroundRect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            backgroundRect.Id = "bgRect";
            backgroundRect.SetAttribute("x", "0");
            backgroundRect.SetAttribute("y", "0");
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");

            // Insert the rectangle after the <style> element but before other content
            svgRoot.InsertBefore(backgroundRect, originalFirst);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
