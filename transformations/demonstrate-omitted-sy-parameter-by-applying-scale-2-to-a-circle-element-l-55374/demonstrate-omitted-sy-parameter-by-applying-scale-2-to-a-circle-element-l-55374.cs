// Task: Demonstrate omitted sy parameter by applying "scale(2)" to a <circle> element; load or create the
//       SVG document, apply the change to an attached shape, and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a <circle> element and set its geometry and fill
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "circle");
            circle.Cx.BaseVal.Value = 150;
            circle.Cy.BaseVal.Value = 150;
            circle.R.BaseVal.Value = 50;
            circle.SetAttribute("fill", "salmon");

            // Apply a uniform scale transformation using the omitted sy parameter (scale(2))
            circle.SetAttribute("transform", "scale(2)");

            // Attach the circle to the SVG document
            svgElement.AppendChild(circle);

            // Save the resulting SVG file
            const string outputFile = "scale-circle.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
