// Task: Create an SVG document containing a visible rectangle with positive dimensions, set fill attribute,
//       apply translate via SetAttribute, then save; attach the rectangle to the SVG root and save a local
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

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 80;

            // Set fill colour using SetAttribute
            rect.SetAttribute("fill", "orange");

            // Apply a translation via the transform attribute using SetAttribute
            rect.SetAttribute("transform", "translate(30,20)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);

            // Inform the user
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
