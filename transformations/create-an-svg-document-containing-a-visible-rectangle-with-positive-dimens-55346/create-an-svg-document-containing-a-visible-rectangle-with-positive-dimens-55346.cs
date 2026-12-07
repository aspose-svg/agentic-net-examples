// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply axis swap
//       matrix "0 1 1 0 0 0" via SetAttribute, then save; attach the rectangle to the SVG root and save a
//       local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Namespace for SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 100;

            // Give the rectangle a visible fill
            rect.SetAttribute("fill", "orange");

            // Apply axis‑swap matrix via the transform attribute
            rect.SetAttribute("transform", "matrix(0,1,1,0,0,0)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
