// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #2e8b57 using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Path for the updated SVG file
        const string outputFile = "output.svg";

        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // ------------------------------------------------------------
            // 1. Add an internal <style> element that defines a CSS class
            // ------------------------------------------------------------
            var styleElement = (Element)document.CreateElementNS(SvgNamespace, "style");
            // The CSS rule sets the fill colour for the class "bg"
            styleElement.TextContent = ".bg { fill: #2e8b57; }";
            // Insert the style element as the first child of <svg>
            svgElement.InsertBefore(styleElement, svgElement.FirstChild);

            // ------------------------------------------------------------
            // 2. Create a rectangle that covers the whole viewBox
            // ------------------------------------------------------------
            var rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            // Position at (0,0)
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;
            // Use percentages to cover the entire viewBox
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");
            // Assign the CSS class defined above
            rectElement.SetAttribute("class", "bg");

            // Insert the rectangle as the first painted element (after <style>)
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // ------------------------------------------------------------
            // 3. Save the modified SVG
            // ------------------------------------------------------------
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
