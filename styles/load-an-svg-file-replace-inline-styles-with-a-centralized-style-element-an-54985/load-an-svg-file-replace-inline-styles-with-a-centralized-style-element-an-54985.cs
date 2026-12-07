// Task: Load an SVG file, replace inline styles with a centralized <style> element, and save the SVG.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Collect CSS rules that will replace the inline styles
            List<string> cssRules = new List<string>();

            // Find every element that has a "style" attribute
            foreach (Element element in document.QuerySelectorAll("[style]"))
            {
                string inlineStyle = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(inlineStyle))
                    continue;

                // Build a selector for the element:
                //   1. Prefer the element's id (#id)
                //   2. Then its first class (.class)
                //   3. Fallback to the tag name (e.g., rect)
                string selector;
                string id = element.GetAttribute("id");
                if (!string.IsNullOrEmpty(id))
                {
                    selector = "#" + id;
                }
                else
                {
                    string classAttr = element.GetAttribute("class");
                    if (!string.IsNullOrEmpty(classAttr))
                    {
                        // Use the first class name if multiple are present
                        selector = "." + classAttr.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
                    }
                    else
                    {
                        selector = element.TagName;
                    }
                }

                // Ensure the style text ends with a semicolon for proper CSS syntax
                if (!inlineStyle.Trim().EndsWith(";"))
                    inlineStyle = inlineStyle.Trim() + ";";

                // Create a CSS rule like "#myId { fill: red; stroke: blue; }"
                cssRules.Add($"{selector} {{ {inlineStyle} }}");

                // Remove the inline style attribute from the element
                element.RemoveAttribute("style");
            }

            // If any rules were generated, create a <style> element and insert it
            if (cssRules.Count > 0)
            {
                // Combine all rules into one CSS block
                string cssContent = string.Join("\n", cssRules);

                // Create the <style> element in the SVG namespace
                Element styleElement = document.CreateElementNS("http://www.w3.org/2000/svg", "style");

                // Add the CSS text as a text node inside the <style> element
                styleElement.AppendChild(document.CreateTextNode(cssContent));

                // Insert the <style> element as the first child of the root <svg>
                Node firstChild = document.RootElement.FirstChild;
                if (firstChild != null)
                {
                    document.RootElement.InsertBefore(styleElement, firstChild);
                }
                else
                {
                    document.RootElement.AppendChild(styleElement);
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine("Saved output.svg");
    }
}
