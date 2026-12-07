// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply skewX of 25
//       degrees then rotate 15 degrees around 10 10 via SetAttribute, then save; attach the rectangle to the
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
            SVGSVGElement svg = document.RootElement;

            // Create a <rect> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Make the rectangle visible
            rect.SetAttribute("fill", "red");

            // Apply skewX then rotate around (10,10) using SetAttribute
            rect.SetAttribute("transform", "skewX(25) rotate(15,10,10)");

            // Attach the rectangle to the SVG root
            svg.AppendChild(rect);

            // Save the SVG file locally
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
