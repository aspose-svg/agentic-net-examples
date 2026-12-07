// Task: Load an SVG, use QuerySelectorAll("g > line") to retrieve line elements, set fill to #336699, and
//       save the document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load the SVG file (input.svg is present in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <line> elements that are direct children of a <g> element
            NodeList lineNodes = svgRoot.QuerySelectorAll("g > line");

            // Update each line's fill attribute to the required color
            foreach (Node node in lineNodes)
            {
                SVGLineElement line = node as SVGLineElement;
                if (line != null)
                {
                    line.SetAttribute("fill", "#336699");
                }
            }

            // Save the modified SVG document
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
