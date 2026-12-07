// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply 270 degree
//       rotation around point 50 50 via SetAttribute, then save; attach the rectangle to the SVG root and
//       save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string OutputFile = "output.svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a rectangle with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;      // X position
            rect.Y.BaseVal.Value = 20;      // Y position
            rect.Width.BaseVal.Value = 60;  // Width > 0
            rect.Height.BaseVal.Value = 40; // Height > 0
            rect.SetAttribute("fill", "orange"); // Make it visible

            // Apply a 270° rotation around point (50,50) using SetAttribute
            rect.SetAttribute("transform", "rotate(270,50,50)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
