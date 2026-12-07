// Task: Load an SVG, change fill color of all <circle> elements to named red, and save the SVG.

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
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <circle> elements in the document
            NodeList circleNodes = svgRoot.QuerySelectorAll("circle");

            // Change the fill attribute of each circle to the named color "red"
            foreach (Node node in circleNodes)
            {
                if (node is SVGCircleElement circle)
                {
                    circle.SetAttribute("fill", "red");
                }
            }

            // Save the modified SVG back to a file
            document.Save("output.svg");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
