// Task: Load an SVG, apply both presentation attributes and CSS rules, and save the combined styled SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the input SVG file
        string inputPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // ------------------------------------------------------------
            // 1. Apply a presentation attribute (fill) to a specific shape
            // ------------------------------------------------------------
            // Find a rectangle with id="rect1" (fallback to any <rect> if not found)
            Element rect = document.QuerySelector("rect#rect1") ?? document.QuerySelector("rect");
            if (rect != null)
            {
                // Set the presentation attribute 'fill' – lowest‑priority style
                rect.SetAttribute("fill", "yellow");
            }

            // ------------------------------------------------------------
            // 2. Add a CSS rule to the existing <style> element
            // ------------------------------------------------------------
            // Locate the first <style> element in the document
            Element styleElement = document.QuerySelector("style");
            if (styleElement != null)
            {
                // Append a new CSS rule that will affect elements with class "shape"
                // (the input SVG already uses class="shape" for its graphic elements)
                string newRule = "\n.shape { stroke: purple; stroke-width: 3; }";
                styleElement.InnerHTML = (styleElement.InnerHTML ?? string.Empty) + newRule;
            }

            // ------------------------------------------------------------
            // 3. Save the combined styled SVG
            // ------------------------------------------------------------
            string outputPath = "styled_output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
