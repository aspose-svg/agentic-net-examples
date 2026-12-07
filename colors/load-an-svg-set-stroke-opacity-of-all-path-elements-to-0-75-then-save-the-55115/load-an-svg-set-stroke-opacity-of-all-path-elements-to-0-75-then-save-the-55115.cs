// Task: Load an SVG, set stroke-opacity of all <path> elements to 0.75, then save the resulting SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the source SVG file (input.svg is in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Select all <path> elements in the document
            var pathElements = root.QuerySelectorAll("path");

            // Set stroke-opacity attribute to 0.75 for each <path>
            foreach (Element path in pathElements)
            {
                path.SetAttribute("stroke-opacity", "0.75");
            }

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
