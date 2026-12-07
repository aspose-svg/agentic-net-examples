// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply translation of
//       100 0 then scaling of 0.5 0.5 using one ordered transform attribute, then save; attach the rectangle
//       to the SVG root and save a local SVG file.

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

            // Create a <rect> element with positive size and a fill color
            var rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 0;          // x position
            rect.Y.BaseVal.Value = 0;          // y position
            rect.Width.BaseVal.Value = 200;    // width > 0
            rect.Height.BaseVal.Value = 100;   // height > 0
            rect.SetAttribute("fill", "red"); // make it visible

            // Apply translation (100,0) then scaling (0.5,0.5) in a single transform attribute
            rect.SetAttribute("transform", "translate(100,0) scale(0.5,0.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
