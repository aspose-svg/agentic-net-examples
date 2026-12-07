// Task: Create an SVG document containing a visible rectangle with positive dimensions, set stroke width,
//       apply scale via SetAttribute, then save; attach the rectangle to the SVG root and save a local SVG
//       file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set geometry and visual attributes
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "50");
            rect.SetAttribute("fill", "blue");
            rect.SetAttribute("stroke", "black");
            rect.SetAttribute("stroke-width", "3"); // required use of SetAttribute

            // Apply a scaling transformation via SetAttribute
            rect.SetAttribute("transform", "scale(1.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
