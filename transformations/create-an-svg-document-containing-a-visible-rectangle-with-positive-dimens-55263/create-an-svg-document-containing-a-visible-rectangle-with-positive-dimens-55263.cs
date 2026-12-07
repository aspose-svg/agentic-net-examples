// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply skewX transformation via SetAttribute on the rectangle's transform attribute,
//       then save; attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            var svgRoot = document.RootElement;

            // Create a <rect> element with positive dimensions
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;      // X position
            rect.Y.BaseVal.Value = 30;      // Y position
            rect.Width.BaseVal.Value = 150; // Width
            rect.Height.BaseVal.Value = 100; // Height
            rect.SetAttribute("fill", "orange"); // Make it visible

            // Apply a skewX transformation using SetAttribute on the transform attribute
            rect.SetAttribute("transform", "skewX(30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
