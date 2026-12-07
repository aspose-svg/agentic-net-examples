// Task: Load an SVG, select paths with QuerySelectorAll, set stroke-width to 3, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select all <path> elements using a CSS selector
            NodeList pathNodes = document.QuerySelectorAll("path");

            // Set stroke-width via inline style on each selected path
            foreach (Node node in pathNodes)
            {
                if (node is SVGPathElement pathElement)
                {
                    // Inline style overrides stylesheet rules
                    pathElement.Style.SetProperty("stroke-width", "3", string.Empty);
                }
            }

            // Save the edited SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
