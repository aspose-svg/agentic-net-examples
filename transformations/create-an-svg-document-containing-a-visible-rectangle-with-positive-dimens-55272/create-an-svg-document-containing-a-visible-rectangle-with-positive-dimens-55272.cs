// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply multiple
//       transformations sequentially using one ordered transform attribute, then save; attach the rectangle
//       to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Namespace for SVG elements
            const string SvgNs = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply multiple transformations in a single ordered transform attribute
            // Order: translate → rotate → scale
            rect.SetAttribute("transform", "translate(30,40) rotate(30) scale(1.2)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine("Saved output.svg");
        }
    }
}
