// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply skewY transformation via SetAttribute, then save; attach the rectangle to the
//       SVG root and save a local SVG file.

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
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 30;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 100;

            // Set a fill colour so the rectangle is visible
            rect.SetAttribute("fill", "green");

            // Apply a skewY transformation using SetAttribute
            rect.SetAttribute("transform", "skewY(30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file to the working directory
            string outputPath = "skewed_rect.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
