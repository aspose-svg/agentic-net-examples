// Task: Load an SVG file, apply global CSS then rewrite inline styles to presentation attributes, and save
//       the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // ------------------------------------------------------------
            // 1. Add a global <style> element with CSS rules.
            // ------------------------------------------------------------
            // Create the <style> element in the SVG namespace.
            Element styleElement = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            // Define CSS rules – only the rules required for this example.
            // Example: make all <rect> elements blue and all <text> elements navy (with !important).
            styleElement.TextContent = "rect { fill: blue; } text { fill: navy !important; font-size: 24px; }";
            // Append the <style> element to the root <svg>.
            document.RootElement.AppendChild(styleElement);

            // ------------------------------------------------------------
            // 2. Rewrite existing inline style attributes as presentation attributes.
            // ------------------------------------------------------------
            // Select every element that has a "style" attribute.
            foreach (Element element in document.QuerySelectorAll("[style]"))
            {
                // Get the raw style string (e.g., "fill: red; stroke-width: 2;").
                string styleValue = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(styleValue))
                    continue;

                // Split into individual declarations.
                string[] declarations = styleValue.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string decl in declarations)
                {
                    // Each declaration is "property: value".
                    string[] parts = decl.Split(new[] { ':' }, 2);
                    if (parts.Length != 2)
                        continue;

                    string property = parts[0].Trim();   // e.g., "fill"
                    string value    = parts[1].Trim();   // e.g., "red"

                    // Write the property as a presentation attribute.
                    // SVG presentation attributes use the same name as the CSS property.
                    element.SetAttribute(property, value);
                }

                // Remove the original inline style attribute.
                element.RemoveAttribute("style");
            }

            // ------------------------------------------------------------
            // 3. Save the modified SVG.
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
