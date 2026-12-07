// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply rotation of 45
//       degrees around 25 75 then scale 1.2 0.8 via SetAttribute, then save; attach the rectangle to the SVG
//       root and save a local SVG file.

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
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and positive size
            rect.X.BaseVal.Value = 10;   // x‑coordinate
            rect.Y.BaseVal.Value = 20;   // y‑coordinate
            rect.Width.BaseVal.Value = 100;   // width > 0
            rect.Height.BaseVal.Value = 60;   // height > 0

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("stroke", "black");
            rect.SetAttribute("stroke-width", "2");

            // Apply rotation around (25,75) then scaling via the "transform" attribute
            rect.SetAttribute("transform", "rotate(45,25,75) scale(1.2,0.8)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file in the current working directory
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
