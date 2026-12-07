// Task: Load an SVG, collect presentation attributes, inline declarations and matching style rules for a
//       selected element, and save a JSON inventory without claiming a computed cascade result.

// Program.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file (assumed to be in the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "inventory.json";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select the element we want to inspect – here we use the element with id="rect1"
            Element element = document.QuerySelector("#rect1");
            if (element == null)
                throw new InvalidOperationException("Element with id 'rect1' not found.");

            // ---------- 1. Presentation attributes ----------
            // Collect all attributes except "style" (inline CSS) and empty values
            var presentationAttributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string name in element.GetAttributeNames())
            {
                if (string.Equals(name, "style", StringComparison.OrdinalIgnoreCase))
                    continue; // skip inline style, handled separately

                string value = element.GetAttribute(name);
                if (!string.IsNullOrWhiteSpace(value))
                    presentationAttributes[name] = value.Trim();
            }

            // ---------- 2. Inline style declaration ----------
            string inlineStyle = element.GetAttribute("style")?.Trim() ?? string.Empty;

            // ---------- 3. Matching CSS style rules ----------
            // Gather all <style> elements and keep those that contain a selector matching the element
            var matchingRules = new List<string>();
            foreach (Element styleElement in document.QuerySelectorAll("style"))
            {
                // The CSS text is stored in the element's inner HTML
                string cssText = styleElement.InnerHTML;
                if (string.IsNullOrWhiteSpace(cssText))
                    continue;

                // Simple heuristic: keep the block if it mentions the element's id, class or tag name
                bool matches = false;
                string id = element.Id;
                if (!string.IsNullOrEmpty(id) && cssText.Contains("#" + id))
                    matches = true;

                // Check each class name
                if (!matches && element.ClassList?.Length > 0)
                {
                    foreach (var cls in element.ClassList)
                    {
                        if (cssText.Contains("." + cls))
                        {
                            matches = true;
                            break;
                        }
                    }
                }

                // Finally, check the tag name
                if (!matches && cssText.Contains(element.TagName, StringComparison.OrdinalIgnoreCase))
                    matches = true;

                if (matches)
                    matchingRules.Add(cssText.Trim());
            }

            // ---------- 4. Build JSON inventory ----------
            var inventory = new
            {
                elementId = element.Id,
                tagName = element.TagName,
                presentationAttributes,
                inlineStyle,
                matchingStyleRules = matchingRules
            };

            // Serialize with indentation for readability
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(inventory, jsonOptions);

            // Save JSON to file
            File.WriteAllText(outputFile, json);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
