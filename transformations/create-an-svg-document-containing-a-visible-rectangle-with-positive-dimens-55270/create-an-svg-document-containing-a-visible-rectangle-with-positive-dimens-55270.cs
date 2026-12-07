// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, combine scale and skewX in transform attribute via SetAttribute, then save; attach
//       the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Namespace URI for SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "red");

            // Combine scale and skewX in the transform attribute
            rect.SetAttribute("transform", "scale(1.5) skewX(20)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
