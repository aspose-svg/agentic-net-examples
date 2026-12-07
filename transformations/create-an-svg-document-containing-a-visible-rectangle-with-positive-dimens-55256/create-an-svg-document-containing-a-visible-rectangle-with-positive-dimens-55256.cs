// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply translate transformation via SetAttribute, then save; attach the rectangle to
//       the SVG root and save a local SVG file.

using Aspose.Svg;
using System;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Namespace for SVG elements
            const string svgNs = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;      // x‑position
            rect.Y.BaseVal.Value = 30;      // y‑position
            rect.Width.BaseVal.Value = 150; // width
            rect.Height.BaseVal.Value = 100; // height

            // Make the rectangle visible
            rect.SetAttribute("fill", "green");

            // Apply a translate transformation using SetAttribute
            rect.SetAttribute("transform", "translate(50, 25)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
