// Task: Load an SVG file, normalize styling then rewrite inline styles to presentation attributes, and save
//       the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (present in the working directory)
        string inputPath = "input.svg";
        // Path for the output SVG file
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get all elements in the document
            var allElements = document.DocumentElement.QuerySelectorAll("*");

            // Iterate over each element
            foreach (Element element in allElements)
            {
                // Process only elements that have an inline style attribute
                if (element.HasAttribute("style"))
                {
                    // Retrieve the style string (e.g., "fill: red; stroke: blue;")
                    string style = element.GetAttribute("style");
                    if (!string.IsNullOrWhiteSpace(style))
                    {
                        // Split the style string into individual declarations
                        string[] declarations = style.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string declaration in declarations)
                        {
                            // Split each declaration into property name and value
                            string[] parts = declaration.Split(new[] { ':' }, 2);
                            if (parts.Length == 2)
                            {
                                string property = parts[0].Trim();   // e.g., "fill"
                                string value    = parts[1].Trim();   // e.g., "red"

                                // Write the property as a presentation attribute on the element
                                // (the attribute name matches the CSS property name)
                                element.SetAttribute(property, value);
                            }
                        }
                    }

                    // Remove the now‑redundant inline style attribute
                    element.RemoveAttribute("style");
                }
            }

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
