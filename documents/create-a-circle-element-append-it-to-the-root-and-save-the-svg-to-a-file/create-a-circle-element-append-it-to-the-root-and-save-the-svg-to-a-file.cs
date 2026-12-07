// Task: Create a circle element, append it to the root, and save the SVG to a file.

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
            var root = document.RootElement;

            // Create a <circle> element in the SVG namespace
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");

            // Define geometry (center at 50,50 with radius 40)
            circle.Cx.BaseVal.Value = 50;
            circle.Cy.BaseVal.Value = 50;
            circle.R.BaseVal.Value = 40;

            // Optional: set a fill colour
            circle.SetAttribute("fill", "red");

            // Append the circle to the root element
            root.AppendChild(circle);

            // Save the SVG to a file in the working directory
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
