// Task: Create an SVG document containing a visible rectangle with positive dimensions, combine translate 10
//       20 and skewX 15 via SetAttribute, then save; attach the rectangle to the SVG root and save a local
//       SVG file.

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

            // Create a <rect> element in the SVG namespace
            const string SvgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");

            // Set geometry (positive dimensions) and a visible fill colour
            rect.X.BaseVal.Value = 30;
            rect.Y.BaseVal.Value = 40;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 80;
            rect.SetAttribute("fill", "orange");

            // Combine translate(10,20) and skewX(15) via SetAttribute
            rect.SetAttribute("transform", "translate(10,20) skewX(15)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
