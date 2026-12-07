// Task: Create an SVG document containing a visible rectangle with positive dimensions, combine translate 20
//       30 and scale 1.5 1.5 via SetAttribute, then save; attach the rectangle to the SVG root and save a
//       local SVG file.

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

            // Create a <rect> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 10;   // x-coordinate
            rect.Y.BaseVal.Value = 10;   // y-coordinate
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 60;

            // Give the rectangle a visible fill colour
            rect.SetAttribute("fill", "orange");

            // Combine translate(20,30) and scale(1.5,1.5) via SetAttribute
            rect.SetAttribute("transform", "translate(20,30) scale(1.5,1.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
