// Task: Load a local SVG file, select all <circle> elements with QuerySelectorAll, change fill to "#00FF00",
//       and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (relative to the working directory)
        const string inputPath = "input.svg";
        // Path for the edited SVG output
        const string outputPath = "output.svg";

        // Load the SVG document from the local file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <circle> elements using a CSS selector
            NodeList circleNodes = svgRoot.QuerySelectorAll("circle");

            // Change the fill attribute of each circle to bright green
            foreach (Node node in circleNodes)
            {
                if (node is SVGCircleElement circle)
                {
                    circle.SetAttribute("fill", "#00FF00");
                }
            }

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
