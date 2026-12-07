// Task: Load an SVG file, change fill by rewriting inline styles, and save the modified SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Path to the SVG file that will be processed.
        string inputPath = "input.svg";
        // Path for the modified SVG output.
        string outputPath = "output.svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all elements in the document.
            var allElements = document.QuerySelectorAll("*");

            // Iterate through each element and rewrite its inline fill style, if present.
            foreach (Element element in allElements)
            {
                // Only SVG elements expose the Style property.
                if (element is SVGElement svgElement)
                {
                    ICSSStyleDeclaration style = svgElement.Style;
                    if (style != null && style.Length > 0)
                    {
                        // Check whether a 'fill' property is defined in the inline style.
                        string currentFill = style.GetPropertyValue("fill");
                        if (!string.IsNullOrEmpty(currentFill))
                        {
                            // Rewrite the 'fill' declaration to a new color (e.g., red).
                            style.SetProperty("fill", "red", string.Empty);
                        }
                    }
                }
            }

            // Save the modified SVG document.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
