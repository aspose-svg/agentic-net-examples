// Task: Create an SVG document containing a visible rectangle with positive dimensions, combine translate,
//       scale, and rotate in one call via SetAttribute on the rectangle's transform attribute, then save;
//       attach the rectangle to the SVG root and save a local SVG file.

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

            // Create a <rect> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position, size and fill color
            rect.X.BaseVal.Value = 20;      // x‑coordinate
            rect.Y.BaseVal.Value = 20;      // y‑coordinate
            rect.Width.BaseVal.Value = 100; // width > 0
            rect.Height.BaseVal.Value = 50; // height > 0
            rect.SetAttribute("fill", "green");

            // Combine translate, scale and rotate in a single transform attribute
            // (translate → move, scale → enlarge, rotate → turn)
            string transformValue = "translate(30,40) scale(1.5) rotate(30)";
            rect.SetAttribute("transform", transformValue); // single SetAttribute call

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            document.Save("output.svg");
        }

        // Inform the user
        Console.WriteLine("Saved output.svg");
    }
}
