// Task: Apply scaling to a <circle> element using matrix "matrix(2,0,0,2,0,0)" and save the SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a <circle> element
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 150;   // X‑center
            circle.Cy.BaseVal.Value = 150;   // Y‑center
            circle.R.BaseVal.Value = 50;     // radius
            circle.SetAttribute("fill", "salmon");

            // Apply scaling via a transformation matrix (scale by 2)
            circle.SetAttribute("transform", "matrix(2,0,0,2,0,0)");

            // Append the circle to the SVG root
            svgElement.AppendChild(circle);

            // Save the resulting SVG file
            string outputPath = "scaled-circle.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
