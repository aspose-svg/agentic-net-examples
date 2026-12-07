// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply skewY 20 then
//       translation of 15 30 using combined SetAttribute string, then save; attach the rectangle to the SVG
//       root and save a local SVG file.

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
            var svgRoot = document.RootElement;

            // Create a <rect> element in the SVG namespace
            var rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set geometry attributes (positive dimensions)
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Set a visible fill colour
            rect.SetAttribute("fill", "red");

            // Apply skewY(20) followed by translate(15,30) via a single transform attribute
            rect.SetAttribute("transform", "skewY(20) translate(15,30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
