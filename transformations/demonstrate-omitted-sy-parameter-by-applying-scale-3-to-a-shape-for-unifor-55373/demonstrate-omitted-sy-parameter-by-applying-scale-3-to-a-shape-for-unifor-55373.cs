// Task: Demonstrate omitted sy parameter by applying "scale(3)" to a shape for uniform scaling; load or
//       create the SVG document, apply the change to an attached shape, and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            var svgRoot = document.RootElement;

            // Create a rectangle shape
            var rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 60;
            rect.Height.BaseVal.Value = 40;
            rect.SetAttribute("fill", "orange");

            // Apply uniform scaling with omitted sy parameter: scale(3)
            rect.SetAttribute("transform", "scale(3)");

            // Add the rectangle to the SVG document
            svgRoot.AppendChild(rect);

            // Save the resulting SVG
            string outputPath = "scale-uniform.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
