// Task: Load an SVG file, rewrite inline style attributes as presentation attributes, and save the modified
//       SVG.

using System;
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
            // Select every element in the document
            var allElements = document.QuerySelectorAll("*");

            foreach (var node in allElements)
            {
                // Only process Element nodes
                if (node is Element element && element.HasAttribute("style"))
                {
                    // Get the raw style attribute value
                    string style = element.GetAttribute("style");
                    if (!string.IsNullOrWhiteSpace(style))
                    {
                        // Split into individual declarations (property: value;)
                        string[] declarations = style.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string decl in declarations)
                        {
                            // Each declaration should contain a ':' separating name and value
                            int colonIndex = decl.IndexOf(':');
                            if (colonIndex > 0)
                            {
                                string property = decl.Substring(0, colonIndex).Trim();
                                string value = decl.Substring(colonIndex + 1).Trim();

                                // Set the property as a presentation attribute on the element
                                // (the attribute name is the same as the CSS property name)
                                if (!string.IsNullOrEmpty(property) && !string.IsNullOrEmpty(value))
                                {
                                    element.SetAttribute(property, value);
                                }
                            }
                        }
                    }

                    // Remove the original inline style attribute
                    element.RemoveAttribute("style");
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
