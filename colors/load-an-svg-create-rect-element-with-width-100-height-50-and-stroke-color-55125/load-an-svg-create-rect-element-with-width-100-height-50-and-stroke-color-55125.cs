// Task: Load an SVG, create <rect> element with width 100, height 50, and stroke color #123456, then save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a new <rect> element in the SVG namespace
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set position and size
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Set the stroke color to #123456
            rect.SetAttribute("stroke", "#123456");

            // Add the rectangle to the SVG document
            svgRoot.AppendChild(rect);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
