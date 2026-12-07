// Task: Load a local SVG file, apply a CSS selector to change fill color of all <path> elements, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the SVG document from the local file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <path> elements using a CSS selector
            NodeList pathNodes = svgRoot.QuerySelectorAll("path");

            // Change the fill color of each path element
            foreach (Node node in pathNodes)
            {
                if (node is SVGPathElement pathElement)
                {
                    pathElement.SetAttribute("fill", "red");
                }
            }

            // Save the modified SVG document
            document.Save(outputFile);
        }

        // Inform the user about the result
        Console.WriteLine($"Saved {outputFile}");
    }
}
