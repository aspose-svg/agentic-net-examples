// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply translation
//       matrix "1 0 0 1 5 5" via SetAttribute, then save; attach the rectangle to the SVG root and save a
//       local SVG file.

// Program.cs
// Creates an SVG document with a rectangle, applies a translation matrix via SetAttribute, and saves it.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string outputFile = "output.svg";

        // Create a new SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element.
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set geometry so the rectangle is visible.
            rect.X.BaseVal.Value = 10;      // X position
            rect.Y.BaseVal.Value = 10;      // Y position
            rect.Width.BaseVal.Value = 120; // Width (positive)
            rect.Height.BaseVal.Value = 80; // Height (positive)

            // Give the rectangle a fill colour.
            rect.SetAttribute("fill", "steelblue");

            // Apply the translation matrix "1 0 0 1 5 5" via SetAttribute.
            rect.SetAttribute("transform", "matrix(1,0,0,1,5,5)");

            // Attach the rectangle to the SVG root.
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
