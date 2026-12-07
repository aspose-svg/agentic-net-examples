// Task: Load an SVG, select rectangles with QuerySelectorAll, set fill to orange, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select all <rect> elements using a CSS selector
            NodeList rectNodes = document.QuerySelectorAll("rect");

            // Set the fill attribute of each rectangle to orange,
            // and also update the inline style if it exists
            foreach (Node node in rectNodes)
            {
                Element rectElement = node as Element;
                if (rectElement != null)
                {
                    rectElement.SetAttribute("fill", "orange");

                    if (rectElement is SVGElement svgElement)
                    {
                        // Update the inline style declaration so it overrides any existing style attribute
                        svgElement.Style.SetProperty("fill", "orange", "");
                    }
                }
            }

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
