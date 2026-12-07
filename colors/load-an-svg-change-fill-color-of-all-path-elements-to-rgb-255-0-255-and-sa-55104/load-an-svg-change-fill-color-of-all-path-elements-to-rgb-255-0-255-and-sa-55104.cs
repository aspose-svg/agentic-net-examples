// Task: Load an SVG, change fill color of all <path> elements to RGB 255,0,255, and save the modified SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Select all <path> elements in the document
            foreach (Element element in svgRoot.QuerySelectorAll("path"))
            {
                // Cast to the strongly‑typed SVGPathElement (optional, not required for SetAttribute)
                SVGPathElement path = element as SVGPathElement;
                if (path != null)
                {
                    // Change the fill colour to RGB(255,0,255)
                    path.SetAttribute("fill", "rgb(255,0,255)");
                }
            }

            // Save the modified SVG back to the working directory
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
