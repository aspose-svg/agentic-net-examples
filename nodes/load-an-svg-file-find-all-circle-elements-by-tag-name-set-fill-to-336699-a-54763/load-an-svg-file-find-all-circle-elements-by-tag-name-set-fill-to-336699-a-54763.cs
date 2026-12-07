// Task: Load an SVG file, find all <circle> elements by tag name, set fill to #336699, and save.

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

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find all <circle> elements
            NodeList circleNodes = svgRoot.QuerySelectorAll("circle");

            // Set the fill attribute for each circle
            foreach (Node node in circleNodes)
            {
                if (node is SVGCircleElement circle)
                {
                    circle.SetAttribute("fill", "#336699");
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
