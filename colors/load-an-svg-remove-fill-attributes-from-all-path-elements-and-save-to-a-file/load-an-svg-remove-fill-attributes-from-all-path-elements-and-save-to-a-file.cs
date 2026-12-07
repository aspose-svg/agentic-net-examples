// Task: Load an SVG, remove fill attributes from all path elements, and save to a file.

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
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find all <path> elements using a CSS selector
            NodeList pathNodes = svgRoot.QuerySelectorAll("path");

            // Remove the 'fill' attribute from each path element
            foreach (var node in pathNodes)
            {
                if (node is Element element && element.HasAttribute("fill"))
                {
                    element.RemoveAttribute("fill");
                }
            }

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
