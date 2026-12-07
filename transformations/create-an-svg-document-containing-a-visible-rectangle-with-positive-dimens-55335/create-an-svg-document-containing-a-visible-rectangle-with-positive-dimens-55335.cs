// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply 90 degree
//       rotation around origin, then save as quarter_rotation.svg; attach the rectangle to the SVG root and
//       save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a rectangle with positive dimensions
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rectElement.X.BaseVal.Value = 0;          // X position
            rectElement.Y.BaseVal.Value = -100;       // Y negative so that after rotation it appears in the visible area
            rectElement.Width.BaseVal.Value = 100;    // Positive width
            rectElement.Height.BaseVal.Value = 50;    // Positive height
            rectElement.SetAttribute("fill", "orange");

            // Apply a 90‑degree rotation around the origin (0,0)
            rectElement.SetAttribute("transform", "rotate(90)");

            // Attach the rectangle to the SVG root
            svgElement.AppendChild(rectElement);

            // Save the SVG file
            const string outputFile = "quarter_rotation.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
