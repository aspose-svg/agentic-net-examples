// Task: Load an SVG, change fill color of all <rect> elements to hexadecimal #00FF00, then save the updated
//       file.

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
            // Access the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Retrieve all <rect> elements in the document using CSS selector
            NodeList rectNodes = svgRoot.QuerySelectorAll("rect");

            // Update the fill attribute of each rectangle to bright green (#00FF00)
            foreach (Node node in rectNodes)
            {
                if (node is SVGRectElement rect)
                {
                    rect.SetAttribute("fill", "#00FF00");
                }
            }

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
