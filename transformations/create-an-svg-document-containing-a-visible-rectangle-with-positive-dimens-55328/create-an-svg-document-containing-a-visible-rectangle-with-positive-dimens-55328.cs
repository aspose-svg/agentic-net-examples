// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply rotate 30
//       degrees around origin then skewY 20 degrees via SetAttribute on the rectangle's transform attribute,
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

            // Create a <rect> element
            const string SvgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");

            // Set rectangle geometry (positive dimensions) and a visible fill
            rect.X.BaseVal.Value = 200;   // X position
            rect.Y.BaseVal.Value = 200;   // Y position
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;
            rect.SetAttribute("fill", "orange");

            // Apply rotate(30) then skewY(20) via the transform attribute
            rect.SetAttribute("transform", "rotate(30) skewY(20)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
