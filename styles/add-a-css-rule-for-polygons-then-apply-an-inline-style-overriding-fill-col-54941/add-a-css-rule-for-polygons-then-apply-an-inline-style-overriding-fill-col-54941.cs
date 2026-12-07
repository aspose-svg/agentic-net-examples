// Task: Add a CSS rule for polygons, then apply an inline style overriding fill color, and save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Namespace for SVG elements
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // ------------------------------------------------------------
            // Add a <style> element that defines a CSS rule for <polygon>
            // ------------------------------------------------------------
            SVGElement styleElement = (SVGElement)document.CreateElementNS(SvgNamespace, "style");
            // The CSS rule – polygons will have a default green fill and black stroke
            styleElement.TextContent = "polygon { fill: green; stroke: black; }";
            // Insert the style element as the first child of <svg>
            root.InsertBefore(styleElement, root.FirstChild);

            // ------------------------------------------------------------
            // Add a <polygon> element with an inline style that overrides fill
            // ------------------------------------------------------------
            SVGPolygonElement polygon = (SVGPolygonElement)document.CreateElementNS(SvgNamespace, "polygon");
            // Define three points for the triangle
            polygon.SetAttribute("points", "50,150 150,150 100,50");
            // Inline style overrides the CSS rule (fill becomes red, stroke stays black)
            polygon.SetAttribute("style", "fill: red; stroke: black;");
            // Append the polygon to the root <svg>
            root.AppendChild(polygon);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
