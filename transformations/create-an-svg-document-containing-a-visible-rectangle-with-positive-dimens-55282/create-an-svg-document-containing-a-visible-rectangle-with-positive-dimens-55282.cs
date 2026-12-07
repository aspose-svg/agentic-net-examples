// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply skewX of 30
//       degrees via SetAttribute, then save as skewX.svg; attach the rectangle to the SVG root and save a
//       local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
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
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply a skewX transformation via SetAttribute
            rect.SetAttribute("transform", "skewX(30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "skewX.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
