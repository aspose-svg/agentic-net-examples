// Task: Create an SVG document containing a visible rectangle with positive dimensions, set stroke
//       attribute, apply rotate via SetAttribute on the rectangle's transform attribute, then save; attach
//       the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // SVG namespace URI
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 50;   // x‑coordinate
            rect.Y.BaseVal.Value = 30;   // y‑coordinate
            rect.Width.BaseVal.Value = 100; // width
            rect.Height.BaseVal.Value = 80; // height

            // Set a visible stroke (different from any default)
            rect.SetAttribute("stroke", "red");
            rect.SetAttribute("stroke-width", "3");

            // Compute centre of the rectangle for rotation
            double cx = rect.X.BaseVal.Value + rect.Width.BaseVal.Value / 2.0;
            double cy = rect.Y.BaseVal.Value + rect.Height.BaseVal.Value / 2.0;

            // Apply rotation about the centre using SetAttribute on the transform attribute
            rect.SetAttribute("transform", $"rotate(45, {cx}, {cy})");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
