// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply rotate of 45
//       degrees around 25 25 via SetAttribute, then save as rotated.svg; attach the rectangle to the SVG
//       root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive size and a visible fill
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;      // X position
            rect.Y.BaseVal.Value = 10;      // Y position
            rect.Width.BaseVal.Value = 80;  // Width > 0
            rect.Height.BaseVal.Value = 60; // Height > 0
            rect.SetAttribute("fill", "orange");

            // Apply a rotation of 45° around point (25,25) using SetAttribute
            rect.SetAttribute("transform", "rotate(45,25,25)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document as "rotated.svg" in the working directory
            string outputFile = "rotated.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
