// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply scale transformation via SetAttribute on the rectangle's transform attribute,
//       then save; attach the rectangle to the SVG root and save a local SVG file.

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
            const string SvgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");

            // Set position and size (positive values)
            rect.X.BaseVal.Value = 10;   // x‑position
            rect.Y.BaseVal.Value = 20;   // y‑position
            rect.Width.BaseVal.Value = 100;  // width
            rect.Height.BaseVal.Value = 50;  // height

            // Give the rectangle a fill colour so it is visible
            rect.SetAttribute("fill", "steelblue");

            // Apply a uniform scale transformation via SetAttribute on the "transform" attribute
            rect.SetAttribute("transform", "scale(2)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
