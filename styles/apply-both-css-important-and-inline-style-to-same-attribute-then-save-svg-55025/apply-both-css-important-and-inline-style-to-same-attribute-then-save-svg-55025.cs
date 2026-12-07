// Task: Apply both CSS !important and inline style to same attribute, then save SVG with the updated styling
//       applied.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths relative to the working directory
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // -----------------------------------------------------------------
            // 1. Add a CSS rule with !important to the existing <style> element
            // -----------------------------------------------------------------
            Element styleElement = document.QuerySelector("style");
            if (styleElement != null)
            {
                // Preserve any existing CSS and append a new rule
                string existingCss = styleElement.InnerHTML ?? string.Empty;
                string newRule = ".shape { fill: blue !important; }";
                styleElement.InnerHTML = existingCss + "\n" + newRule;
            }

            // ---------------------------------------------------------------
            // 2. Apply an inline style to a specific element (e.g., rect#rect1)
            // ---------------------------------------------------------------
            Element targetElement = document.QuerySelector("#rect1");
            if (targetElement != null)
            {
                // Inline style takes the form "fill: …; stroke: …"
                targetElement.SetAttribute("style", "fill: red; stroke: black");
            }

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
