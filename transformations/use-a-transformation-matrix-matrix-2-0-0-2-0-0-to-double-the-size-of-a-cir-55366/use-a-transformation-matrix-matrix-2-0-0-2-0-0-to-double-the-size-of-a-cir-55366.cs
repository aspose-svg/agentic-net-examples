// Task: Use a transformation matrix "matrix(2,0,0,2,0,0)" to double the size of a <circle> element via its
//       transform attribute; load or create the SVG document, apply the change to an attached shape, and
//       save a local SVG file.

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
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <circle> element
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 100;   // center X
            circle.Cy.BaseVal.Value = 100;   // center Y
            circle.R.BaseVal.Value = 40;     // radius
            circle.SetAttribute("fill", "salmon");

            // Apply a transformation matrix that doubles the size
            circle.SetAttribute("transform", "matrix(2,0,0,2,0,0)");

            // Append the circle to the SVG root
            svgRoot.AppendChild(circle);

            // Save the resulting SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
