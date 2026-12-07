// Task: Create a <circle>, set its cx and cy attributes, then apply uniform scaling with "scale(1.1)" and
//       save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // SVG namespace URI
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <circle> element
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");

            // Set required position attributes
            circle.Cx.BaseVal.Value = 100f; // example cx
            circle.Cy.BaseVal.Value = 100f; // example cy
            circle.R.BaseVal.Value = 50f;   // radius to make the circle visible

            // Apply uniform scaling using the transform attribute
            circle.SetAttribute("transform", "scale(1.1)");

            // Append the circle to the SVG root
            svgElement.AppendChild(circle);

            // Save the SVG file
            const string outputFile = "scaled-circle.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
