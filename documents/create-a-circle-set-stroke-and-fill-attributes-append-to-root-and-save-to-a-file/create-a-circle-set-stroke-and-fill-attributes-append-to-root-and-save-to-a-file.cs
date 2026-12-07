// Task: Create a circle, set stroke and fill attributes, append to root, and save to a file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI required for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a <circle> element
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");

            // Set geometry: centre at (50,50) with radius 40
            circle.Cx.BaseVal.Value = 50;
            circle.Cy.BaseVal.Value = 50;
            circle.R.BaseVal.Value = 40;

            // Set visual attributes
            circle.SetAttribute("stroke", "black");
            circle.SetAttribute("fill", "red");

            // Append the circle to the document root
            root.AppendChild(circle);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
