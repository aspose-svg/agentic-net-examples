// Task: Load SVG, select all elements with a given stroke using QuerySelectorAll, change the stroke color,
//       then save.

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

            // Select all elements that belong to the ".shape" class
            NodeList shapeElements = svgRoot.QuerySelectorAll(".shape");

            // Apply an inline style to change the stroke color
            foreach (Node node in shapeElements)
            {
                if (node is Element element)
                {
                    element.SetAttribute("style", "stroke: red;");
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
