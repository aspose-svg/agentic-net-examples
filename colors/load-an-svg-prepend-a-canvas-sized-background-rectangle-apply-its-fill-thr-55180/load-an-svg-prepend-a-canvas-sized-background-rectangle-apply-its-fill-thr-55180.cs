// Task: Load an SVG, prepend a canvas-sized background rectangle, apply its fill through a CSS rule, and
//       save.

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

            // Create a <rect> element that covers the whole canvas
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position at (0,0)
            backgroundRect.X.BaseVal.Value = 0;
            backgroundRect.Y.BaseVal.Value = 0;

            // Make the rectangle span the full width and height of the SVG canvas
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");

            // Assign an id so it can be targeted by CSS
            backgroundRect.Id = "bgRect";

            // Create an internal <style> element with a rule for the rectangle
            var styleElement = (SVGStyleElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "style");
            styleElement.TextContent = "#bgRect { fill: #ffcc00; }";

            // Insert the style element and the rectangle as the first children
            Node originalFirst = svgRoot.FirstChild;
            svgRoot.InsertBefore(styleElement, originalFirst);
            svgRoot.InsertBefore(backgroundRect, originalFirst);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }
    }
}
