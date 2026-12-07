// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply matrix "2 0 0
//       2 0 0" to double size, then save as double_matrix.svg; attach the rectangle to the SVG root and save
//       a local SVG file.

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
            SVGSVGElement svgElement = document.RootElement;

            // Create a <rect> element with positive dimensions
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            rectElement.X.BaseVal.Value = 10;      // X position
            rectElement.Y.BaseVal.Value = 10;      // Y position
            rectElement.Width.BaseVal.Value = 50;  // Width
            rectElement.Height.BaseVal.Value = 30; // Height
            rectElement.SetAttribute("fill", "red"); // Make it visible

            // Apply a matrix transform that doubles the size
            rectElement.SetAttribute("transform", "matrix(2,0,0,2,0,0)");

            // Attach the rectangle to the SVG root
            svgElement.AppendChild(rectElement);

            // Save the SVG document
            string outputPath = "double_matrix.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
