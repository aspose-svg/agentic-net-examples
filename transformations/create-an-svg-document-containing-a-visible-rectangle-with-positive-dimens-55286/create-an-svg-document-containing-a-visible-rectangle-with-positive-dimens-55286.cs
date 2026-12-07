// Task: Create an SVG document containing a visible rectangle with positive dimensions, combine rotate 90 0
//       0 and skewY 10 via SetAttribute on the rectangle's transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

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
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Position the rectangle so that after rotate(90,0,0) and skewY(10) it stays visible
            rect.X.BaseVal.Value = 100;    // X coordinate before transformation
            rect.Y.BaseVal.Value = -276;   // Y coordinate before transformation
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 100;

            // Set a fill colour (different from default)
            rect.SetAttribute("fill", "red");

            // Combine rotate(90,0,0) and skewY(10) via SetAttribute on the transform attribute
            rect.SetAttribute("transform", "rotate(90,0,0) skewY(10)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
