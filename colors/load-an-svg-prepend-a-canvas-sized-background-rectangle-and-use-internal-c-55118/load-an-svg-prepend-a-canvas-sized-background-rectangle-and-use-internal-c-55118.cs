// Task: Load an SVG, prepend a canvas-sized background rectangle and use internal CSS to set its fill to
//       #EFEFEF, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create (or reuse) a <style> element and add a CSS rule for the background rectangle
            var styleElement = (Element)document.CreateElementNS(SvgNamespace, "style");
            styleElement.TextContent = "#bgRect { fill: #EFEFEF; }";
            // Insert the style element as the very first child of <svg>
            svgRoot.InsertBefore(styleElement, svgRoot.FirstChild);

            // Create a rectangle that covers the whole canvas
            var backgroundRect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            backgroundRect.SetAttribute("id", "bgRect");
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");

            // Insert the rectangle right after the <style> element so it appears behind other graphics
            svgRoot.InsertBefore(backgroundRect, styleElement.NextSibling);

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
