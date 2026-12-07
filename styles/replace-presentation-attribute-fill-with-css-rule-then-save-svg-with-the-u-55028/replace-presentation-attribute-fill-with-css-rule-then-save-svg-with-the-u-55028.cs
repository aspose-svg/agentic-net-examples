// Task: Replace presentation attribute fill with CSS rule, then save SVG with the updated styling applied.

// Program.cs
// Replaces every presentation attribute "fill" with an equivalent CSS rule
// and saves the updated SVG.

using System;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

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
            // Find all elements that have a presentation attribute "fill"
            NodeList fillElements = document.QuerySelectorAll("[fill]");

            // Build CSS rules that replace the removed attributes
            var cssBuilder = new StringBuilder();

            foreach (Element element in fillElements)
            {
                // Get the current fill value
                string fillValue = element.GetAttribute("fill");
                if (string.IsNullOrEmpty(fillValue))
                    continue;

                // Remove the presentation attribute
                element.RemoveAttribute("fill");

                // Determine a selector – use the element's id if present,
                // otherwise fall back to the tag name.
                string selector = !string.IsNullOrEmpty(element.Id)
                    ? $"#{element.Id}"
                    : element.TagName;

                // Append a CSS rule that sets the same fill colour.
                cssBuilder.AppendLine($"{selector} {{ fill: {fillValue}; }}");
            }

            // If any rules were generated, add them to the existing <style> element.
            if (cssBuilder.Length > 0)
            {
                // Locate the first <style> element in the document.
                Element styleElement = document.QuerySelector("style");

                if (styleElement != null)
                {
                    // Append the new rules to the existing style block.
                    styleElement.InnerHTML += cssBuilder.ToString();
                }
                else
                {
                    // No <style> element exists – create one and append it to <svg>.
                    // The DOM API provides CreateElement for element creation.
                    Element newStyle = document.CreateElement("style");
                    newStyle.InnerHTML = cssBuilder.ToString();
                    document.DocumentElement.AppendChild(newStyle);
                }
            }

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
