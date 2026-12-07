// Task: Load an SVG, create a new <circle> with fill color #FF8800, add it to the document, then save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the output SVG file
        const string outputPath = "output.svg";

        // SVG namespace URI required for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a new <circle> element in the SVG namespace
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");

            // Define geometry (position and radius) – values chosen arbitrarily
            circle.Cx.BaseVal.Value = 100;   // x‑coordinate of the centre
            circle.Cy.BaseVal.Value = 100;   // y‑coordinate of the centre
            circle.R.BaseVal.Value = 50;     // radius

            // Set the fill colour to the required hex value
            circle.SetAttribute("fill", "#FF8800");

            // Append the new circle to the root <svg> element
            svgRoot.AppendChild(circle);

            // Save the modified document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
