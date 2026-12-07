// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply skewX transformation via SetAttribute, then save; attach the rectangle to the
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

            // Create a <rect> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;      // x position
            rect.Y.BaseVal.Value = 30;      // y position
            rect.Width.BaseVal.Value = 150; // width
            rect.Height.BaseVal.Value = 80; // height

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply a skewX transformation using SetAttribute
            rect.SetAttribute("transform", "skewX(25)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file in the working directory
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
