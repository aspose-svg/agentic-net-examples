// Task: Load an SVG, replace a specific <circle> node with a <rect> node using node replacement, and save
//       the file.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the sandbox)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // SVG namespace required for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Locate the specific <circle> to replace (by its id)
            SVGCircleElement circle = svgRoot.QuerySelector("#circle1") as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("Circle with id 'circle1' not found.");

            // Create a new <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Transfer geometry from the circle to the rectangle
            float cx = circle.Cx.BaseVal.Value;
            float cy = circle.Cy.BaseVal.Value;
            float r  = circle.R.BaseVal.Value;

            rect.X.BaseVal.Value = cx - r;
            rect.Y.BaseVal.Value = cy - r;
            rect.Width.BaseVal.Value  = 2 * r;
            rect.Height.BaseVal.Value = 2 * r;

            // Optional: give the rectangle a visible stroke
            rect.SetAttribute("stroke", "black");
            rect.SetAttribute("fill", "none");

            // Replace the circle node with the new rectangle node
            Node parent = circle.ParentNode;
            parent.ReplaceChild(rect, circle);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
