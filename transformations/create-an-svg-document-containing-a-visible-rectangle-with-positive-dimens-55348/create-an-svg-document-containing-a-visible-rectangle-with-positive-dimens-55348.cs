// Task: Create an SVG document containing a visible rectangle with positive dimensions, combine translate,
//       scale, and rotate in one attribute via SetAttribute, then save; attach the rectangle to the SVG root
//       and save a local SVG file.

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
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 80;

            // Fill the rectangle so it is visible
            rect.SetAttribute("fill", "orange");

            // Combine translate, scale, and rotate in a single transform attribute
            string transform = "translate(30,40) scale(1.5) rotate(30)";
            rect.SetAttribute("transform", transform);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
