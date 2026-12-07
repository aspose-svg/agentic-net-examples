// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply 180 degree
//       rotation around its center via SetAttribute, then save; attach the rectangle to the SVG root and
//       save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            var svgRoot = document.RootElement;

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;    // X position
            rect.Y.BaseVal.Value = 50;    // Y position
            rect.Width.BaseVal.Value = 200; // Width (positive)
            rect.Height.BaseVal.Value = 100; // Height (positive)
            rect.SetAttribute("fill", "orange"); // Make it visible

            // Compute the rectangle's centre
            double cx = rect.X.BaseVal.Value + rect.Width.BaseVal.Value / 2.0;
            double cy = rect.Y.BaseVal.Value + rect.Height.BaseVal.Value / 2.0;

            // Apply a 180° rotation around the centre using SetAttribute
            rect.SetAttribute("transform", $"rotate(180, {cx}, {cy})");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
