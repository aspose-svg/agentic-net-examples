// Task: Load an SVG, edit attributes of all <rect> elements using the CSS selector "rect", and save the
//       document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select all <rect> elements
            NodeList rectNodes = document.QuerySelectorAll("rect");

            foreach (Node node in rectNodes)
            {
                if (node is SVGRectElement rect)
                {
                    // Remove any inline style that would override presentation attributes
                    if (rect.HasAttribute("style"))
                    {
                        rect.RemoveAttribute("style");
                    }

                    // Apply new presentation attributes
                    rect.SetAttribute("stroke", "red");
                    rect.SetAttribute("stroke-width", "2");
                    rect.SetAttribute("fill", "#CCCCCC");
                }
            }

            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
