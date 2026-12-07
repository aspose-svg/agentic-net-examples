// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply translation of
//       5 5, then save as tiny_translation.svg; attach the rectangle to the SVG root and save a local SVG
//       file.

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
            rect.X.BaseVal.Value = 0;          // X position
            rect.Y.BaseVal.Value = 0;          // Y position
            rect.Width.BaseVal.Value = 50;     // Width > 0
            rect.Height.BaseVal.Value = 30;    // Height > 0
            rect.SetAttribute("fill", "red"); // Make it visible

            // Apply a translation of (5,5) using the transform attribute
            rect.SetAttribute("transform", "translate(5,5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "tiny_translation.svg";
            document.Save(outputPath);
        }

        Console.WriteLine("Saved tiny_translation.svg");
    }
}
