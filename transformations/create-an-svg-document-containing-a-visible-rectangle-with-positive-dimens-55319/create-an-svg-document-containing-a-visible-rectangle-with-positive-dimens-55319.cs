// Task: Create an SVG document containing a visible rectangle with positive dimensions, combine translate,
//       rotate, and skewY in transform attribute via SetAttribute, then save; attach the rectangle to the
//       SVG root and save a local SVG file.

using System;
using Aspose.Svg;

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
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 80;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Combine translate, rotate, and skewY in the transform attribute
            rect.SetAttribute("transform", "translate(30,20) rotate(45) skewY(10)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
