// Task: Append the newly created <circle> element to the SVG DOM using AppendChild() before saving; load or
//       create the SVG document, apply the change to an attached shape, and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to an existing SVG file that contains some shapes.
        const string inputFile = "shapes.svg";
        // Output file name.
        const string outputFile = "output.svg";
        // SVG namespace URI.
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element.
            var svgRoot = document.RootElement;

            // Create a new <circle> element in the SVG namespace.
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            // Define geometry.
            circle.Cx.BaseVal.Value = 120;
            circle.Cy.BaseVal.Value = 80;
            circle.R.BaseVal.Value = 40;
            // Set a fill color.
            circle.SetAttribute("fill", "#FF6600");

            // Append the newly created circle to the document tree.
            svgRoot.AppendChild(circle);

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine("Saved " + outputFile);
    }
}
