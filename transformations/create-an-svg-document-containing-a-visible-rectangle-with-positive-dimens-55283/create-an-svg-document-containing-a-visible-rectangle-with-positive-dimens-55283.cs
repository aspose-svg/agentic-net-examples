// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply skewY of 15
//       degrees via SetAttribute, then save as skewY.svg; attach the rectangle to the SVG root and save a
//       local SVG file.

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
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 80;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply a skewY transformation using SetAttribute
            rect.SetAttribute("transform", "skewY(15)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document
            const string outputFile = "skewY.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
