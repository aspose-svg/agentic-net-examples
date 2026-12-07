// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply skewY transformation via SetAttribute on the rectangle's transform attribute,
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
            var svgRoot = document.RootElement;

            // Namespace for SVG elements
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 40;      // x position
            rect.Y.BaseVal.Value = 30;      // y position
            rect.Width.BaseVal.Value = 120; // width
            rect.Height.BaseVal.Value = 80; // height

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply a skewY transformation via SetAttribute
            rect.SetAttribute("transform", "skewY(25)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
