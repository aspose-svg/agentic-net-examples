// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #b22222 using an internal CSS rule, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element that covers the whole viewBox using 100% width/height.
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            backgroundRect.SetAttribute("x", "0");
            backgroundRect.SetAttribute("y", "0");
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");
            // Assign a class so the fill can be set via an internal CSS rule.
            backgroundRect.SetAttribute("class", "bg");

            // Insert the rectangle as the first child (it will appear behind painted content).
            svgRoot.InsertBefore(backgroundRect, svgRoot.FirstChild);

            // Create a <style> element containing an internal CSS rule for the rectangle.
            Element styleElement = document.CreateElementNS(
                "http://www.w3.org/2000/svg", "style");
            // The TextContent property holds the CSS text inside the <style> element.
            styleElement.TextContent = ".bg { fill:#b22222; }";

            // Insert the style element before the rectangle (style is not painted).
            svgRoot.InsertBefore(styleElement, backgroundRect);

            // Save the modified SVG to a new file.
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
