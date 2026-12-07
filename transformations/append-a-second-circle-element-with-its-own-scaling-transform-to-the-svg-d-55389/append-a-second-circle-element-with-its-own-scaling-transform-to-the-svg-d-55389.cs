// Task: Append a second <circle> element with its own scaling transform to the SVG DOM using AppendChild()
//       and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a new <circle> element
            SVGCircleElement newCircle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            newCircle.Cx.BaseVal.Value = 200;          // X‑coordinate of the centre
            newCircle.Cy.BaseVal.Value = 150;          // Y‑coordinate of the centre
            newCircle.R.BaseVal.Value = 40;            // Radius
            newCircle.SetAttribute("fill", "orange"); // Fill colour

            // Apply a scaling transform to this circle (e.g., 1.5×)
            newCircle.SetAttribute("transform", "scale(1.5)");

            // Append the new circle as the last child of the <svg> element
            svgRoot.AppendChild(newCircle);

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
