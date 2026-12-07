// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #20b2aa using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a rectangle that covers the whole viewBox
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = 0;
            rectElement.Y.BaseVal.Value = 0;
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");
            rectElement.SetAttribute("id", "bgRect"); // selector for CSS rule

            // Create an internal <style> element with a rule for the rectangle
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            styleElement.TextContent = "#bgRect { fill: #20b2aa; }";

            // Insert the style element first, then the rectangle, before existing content
            Node originalFirst = svgElement.FirstChild;
            svgElement.InsertBefore(styleElement, originalFirst);
            svgElement.InsertBefore(rectElement, originalFirst);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine("Saved " + outputFile);
    }
}
