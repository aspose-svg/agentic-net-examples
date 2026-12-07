// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #ff6347 using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <style> element with an internal CSS rule for the background rectangle
            SVGStyleElement styleElement = (SVGStyleElement)document.CreateElementNS(SvgNamespace, "style");
            styleElement.TextContent = "#bgRect { fill: #ff6347; }";

            // Insert the style element as the first child of <svg>
            svgRoot.InsertBefore(styleElement, svgRoot.FirstChild);

            // Create a <rect> element that covers the whole canvas
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            backgroundRect.SetAttribute("id", "bgRect");
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");

            // Insert the rectangle right after the style element (still before other graphics)
            svgRoot.InsertBefore(backgroundRect, styleElement.NextSibling);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
