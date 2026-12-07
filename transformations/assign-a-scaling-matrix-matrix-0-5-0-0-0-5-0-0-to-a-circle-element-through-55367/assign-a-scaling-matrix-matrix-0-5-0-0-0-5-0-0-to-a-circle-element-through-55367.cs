// Task: Assign a scaling matrix "matrix(0.5,0,0,0.5,0,0)" to a <circle> element through its transform
//       attribute; load or create the SVG document, apply the change to an attached shape, and save a local
//       SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <circle> element and set its geometry
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 100;   // X‑center
            circle.Cy.BaseVal.Value = 100;   // Y‑center
            circle.R.BaseVal.Value = 50;     // radius
            circle.SetAttribute("fill", "red");

            // Assign the scaling matrix via the transform attribute
            circle.SetAttribute("transform", "matrix(0.5,0,0,0.5,0,0)");

            // Append the circle to the SVG root
            svgRoot.AppendChild(circle);

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
