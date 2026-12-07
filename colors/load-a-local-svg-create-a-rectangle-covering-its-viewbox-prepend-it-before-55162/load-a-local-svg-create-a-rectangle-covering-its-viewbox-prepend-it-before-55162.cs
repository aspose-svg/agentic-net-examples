// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #add8e6 using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <style> element with an internal CSS rule for the background rectangle
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGStyleElement styleElement = (SVGStyleElement)document.CreateElementNS(SvgNamespace, "style");
            styleElement.TextContent = "#bgRect { fill: #add8e6; }";

            // Insert the <style> element as the first child
            Node originalFirst = svgRoot.FirstChild;
            svgRoot.InsertBefore(styleElement, originalFirst);

            // Create the background <rect> element covering the whole viewBox
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");
            rect.Id = "bgRect"; // matches the CSS selector

            // Insert the rectangle after the <style> element (before the original first child)
            svgRoot.InsertBefore(rect, originalFirst);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
