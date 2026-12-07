// Task: Apply matrix scaling of 1.3 to a <circle> element with fill attribute and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <circle> element with a fill colour
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 150;   // centre X
            circle.Cy.BaseVal.Value = 150;   // centre Y
            circle.R.BaseVal.Value = 50;     // radius
            circle.SetAttribute("fill", "salmon");

            // Build a scaling matrix (uniform scale factor 1.3)
            SVGMatrix matrix = svgRoot.CreateSVGMatrix();   // identity matrix
            matrix = matrix.Scale(1.3f);                    // apply scaling

            // Convert the matrix to the SVG transform attribute string
            string transform = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";
            circle.SetAttribute("transform", transform);

            // Append the circle to the document
            svgRoot.AppendChild(circle);

            // Save the resulting SVG
            string outputPath = "scaled-circle.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
