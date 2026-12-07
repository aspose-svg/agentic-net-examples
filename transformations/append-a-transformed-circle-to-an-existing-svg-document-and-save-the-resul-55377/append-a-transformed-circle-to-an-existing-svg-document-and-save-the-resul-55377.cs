// Task: Append a transformed <circle> to an existing SVG document and save the result to a new file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a new <circle> element
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 300;          // centre X
            circle.Cy.BaseVal.Value = 150;          // centre Y
            circle.R.BaseVal.Value = 40;            // radius
            circle.SetAttribute("fill", "none");    // no fill
            circle.SetAttribute("stroke", "red");   // red stroke
            circle.SetAttribute("stroke-width", "5");

            // Apply a visible transformation (rotate about centre then translate)
            circle.SetAttribute("transform", "rotate(45,300,150) translate(30,0)");

            // Append the transformed circle to the document
            root.AppendChild(circle);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
