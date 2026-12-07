// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply translate of
//       50 100 via SetAttribute, then save as translated.svg; attach the rectangle to the SVG root and save
//       a local SVG file.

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
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set position and positive size
            rect.X.BaseVal.Value = 10;   // x‑coordinate
            rect.Y.BaseVal.Value = 20;   // y‑coordinate
            rect.Width.BaseVal.Value = 100;   // width > 0
            rect.Height.BaseVal.Value = 50;   // height > 0

            // Make the rectangle visible
            rect.SetAttribute("fill", "green");

            // Apply a translate(50,100) using SetAttribute as required
            rect.SetAttribute("transform", "translate(50,100)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the document to a local file
            document.Save("translated.svg");
        }

        Console.WriteLine("Saved translated.svg");
    }
}
