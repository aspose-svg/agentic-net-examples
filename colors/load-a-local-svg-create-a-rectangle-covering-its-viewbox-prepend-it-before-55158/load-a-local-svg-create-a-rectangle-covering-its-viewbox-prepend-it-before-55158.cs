// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #d2691e using an internal CSS rule, and save the updated SVG.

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

            // Create a <rect> element that will act as the background
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position the rectangle at the origin and make it cover the whole viewBox
            backgroundRect.X.BaseVal.Value = 0;
            backgroundRect.Y.BaseVal.Value = 0;
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");

            // Assign a class so we can style it with an internal CSS rule
            backgroundRect.SetAttribute("class", "bg");

            // Insert the rectangle as the first child of <svg> (behind all painted content)
            svgRoot.InsertBefore(backgroundRect, svgRoot.FirstChild);

            // Create a <style> element that defines the fill colour for the .bg class
            Element styleElement = document.CreateElementNS(
                "http://www.w3.org/2000/svg", "style");
            // The CSS rule: .bg { fill:#d2691e; }
            styleElement.TextContent = ".bg { fill:#d2691e; }";

            // Insert the style element before the rectangle (order does not affect rendering)
            svgRoot.InsertBefore(styleElement, backgroundRect);

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
