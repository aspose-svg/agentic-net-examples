// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply matrix "1 0 0
//       1 10 20" via SetAttribute, then save as matrix.svg; attach the rectangle to the SVG root and save a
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

            // Create a <rect> element with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 0;      // X position
            rect.Y.BaseVal.Value = 0;      // Y position
            rect.Width.BaseVal.Value = 100; // Width > 0
            rect.Height.BaseVal.Value = 50; // Height > 0
            rect.SetAttribute("fill", "red"); // Make it visible

            // Apply the transformation matrix via SetAttribute
            rect.SetAttribute("transform", "matrix(1 0 0 1 10 20)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputFile = "matrix.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
