// Task: Load an existing SVG file, add a new element to its DOM, and save the modified SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the existing SVG file (provided in the sandbox)
        string inputPath = "input.svg";
        // Path for the modified SVG output
        string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a new <circle> element in the SVG namespace
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            // Define geometry
            circle.Cx.BaseVal.Value = 200;
            circle.Cy.BaseVal.Value = 150;
            circle.R.BaseVal.Value = 40;
            // Set a fill colour
            circle.SetAttribute("fill", "#FF5733");

            // Append the new circle to the document tree
            root.AppendChild(circle);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
