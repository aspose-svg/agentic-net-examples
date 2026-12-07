// Task: Create an SVG document containing a visible rectangle with positive dimensions, set width and
//       height, apply scale via SetAttribute, then save; attach the rectangle to the SVG root and save a
//       local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;      // x-coordinate
            rect.Y.BaseVal.Value = 20;      // y-coordinate
            rect.Width.BaseVal.Value = 120; // width > 0
            rect.Height.BaseVal.Value = 80; // height > 0

            // Make the rectangle visible
            rect.SetAttribute("fill", "steelblue");

            // Apply a scaling transformation using SetAttribute
            rect.SetAttribute("transform", "scale(1.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
