// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply skewY of 45
//       degrees via SetAttribute, then save; attach the rectangle to the SVG root and save a local SVG file.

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
            var svgRoot = document.RootElement;

            // Namespace for SVG elements
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "green");

            // Apply a skewY(45) transformation using SetAttribute
            rect.SetAttribute("transform", "skewY(45)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file to the working directory
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
