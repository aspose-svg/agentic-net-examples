// Task: Reference the filter on a circle element using filter attribute, and save the modified SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find the first <circle> element in the document
            var circles = svgRoot.GetElementsByTagName("circle");
            if (circles.Length == 0)
                throw new InvalidOperationException("No <circle> element found in the SVG.");

            SVGCircleElement circle = circles[0] as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("The first <circle> element could not be cast.");

            // Reference the existing filter (blurFilter1) on the circle using the filter attribute
            circle.SetAttribute("filter", "url(#blurFilter1)");

            // Save the modified SVG to a new file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
