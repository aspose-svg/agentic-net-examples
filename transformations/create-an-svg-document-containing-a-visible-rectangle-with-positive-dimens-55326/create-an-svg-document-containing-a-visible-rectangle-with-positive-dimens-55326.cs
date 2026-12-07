// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply matrix
//       combining scaling 2x and translation 20 30 via SetAttribute on the rectangle's transform attribute,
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

            // Create a <rect> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set geometry: positive position and size
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Fill colour so the rectangle is visible
            rect.SetAttribute("fill", "red");

            // Apply a combined scale (2×) and translate (20,30) via a matrix string
            rect.SetAttribute("transform", "matrix(2,0,0,2,20,30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
