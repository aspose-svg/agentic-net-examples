// Task: Load an SVG, select line elements with QuerySelectorAll, set stroke-width to 2, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (relative to the working directory)
        string inputPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <line> elements using a CSS selector
            NodeList lineNodes = svgRoot.QuerySelectorAll("line");

            // Update each line's stroke-width via inline style (overrides stylesheet rules)
            foreach (Node node in lineNodes)
            {
                SVGLineElement line = node as SVGLineElement;
                if (line != null)
                {
                    // Cast to SVGElement to access the Style property
                    if (line is SVGElement svgElement)
                    {
                        svgElement.Style.SetProperty("stroke-width", "2", string.Empty);
                    }
                    else
                    {
                        // Fallback – set attribute directly
                        line.SetAttribute("stroke-width", "2");
                    }
                }
            }

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine("Saved " + outputPath);
        }
    }
}
