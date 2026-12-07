// Task: Load an SVG, set presentation attribute opacity, add CSS rule for same property, save SVG.

// Program.cs
// Loads an SVG, sets a presentation attribute (opacity), adds an internal CSS rule for the same property, and saves the result.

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

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Root <svg> element
            SVGSVGElement root = document.RootElement;

            // 1. Set the presentation attribute "opacity" on the root element
            root.SetAttribute("opacity", "0.5");

            // 2. Ensure there is a <style> element and add a CSS rule for opacity
            // Try to find an existing <style> element
            var styleElement = root.QuerySelector("style") as Element;

            if (styleElement == null)
            {
                // Create a new <style> element and insert it as the first child of <svg>
                styleElement = (Element)document.CreateElementNS(SvgNamespace, "style");
                root.InsertBefore(styleElement, root.FirstChild);
            }

            // Append the CSS rule (use the "svg" selector to target the root element)
            const string cssRule = "svg { opacity: 0.5; }";

            // Preserve any existing CSS content
            string existing = styleElement.TextContent ?? string.Empty;
            styleElement.TextContent = string.IsNullOrWhiteSpace(existing)
                ? cssRule
                : $"{existing}\n{cssRule}";

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
