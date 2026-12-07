// Task: Load an SVG, set fill-opacity of all <ellipse> elements to 0.4, and write updated SVG to disk.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Recursively set fill-opacity on all <ellipse> elements
            SetEllipseFillOpacity(root);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }

    // Walk the DOM tree and update each SVGEllipseElement
    private static void SetEllipseFillOpacity(Element element)
    {
        foreach (Element child in element.Children)
        {
            if (child is SVGEllipseElement ellipse)
            {
                // Set the fill-opacity attribute to 0.4
                ellipse.SetAttribute("fill-opacity", "0.4");
            }

            // Recurse into child nodes
            SetEllipseFillOpacity(child);
        }
    }
}
