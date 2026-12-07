// Task: Load SVG, set stroke-opacity to 0.4 on a group of elements selected by QuerySelectorAll, then save.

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
            // Select all <g> (group) elements using a CSS selector
            NodeList groups = document.QuerySelectorAll("g");

            // Apply stroke-opacity="0.4" to each selected group
            foreach (Node node in groups)
            {
                // Cast the node to Element to access SetAttribute
                Element element = node as Element;
                if (element != null)
                {
                    element.SetAttribute("stroke-opacity", "0.4");
                }
            }

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
