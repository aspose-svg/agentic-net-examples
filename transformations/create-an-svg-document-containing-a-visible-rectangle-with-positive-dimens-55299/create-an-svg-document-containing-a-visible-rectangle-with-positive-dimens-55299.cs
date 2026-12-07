// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply uniform
//       scaling factor 0.75 via SetAttribute on the rectangle's transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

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

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;   // x-coordinate
            rect.Y.BaseVal.Value = 20;   // y-coordinate
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply uniform scaling factor 0.75 via the transform attribute
            rect.SetAttribute("transform", "scale(0.75)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
