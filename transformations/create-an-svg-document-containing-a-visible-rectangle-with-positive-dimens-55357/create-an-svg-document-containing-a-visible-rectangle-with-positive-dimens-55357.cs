// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply matrix with
//       rotation 45 and translation 10 10 via SetAttribute on the rectangle's transform attribute, then
//       save; attach the rectangle to the SVG root and save a local SVG file.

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
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set geometry (positive dimensions) and a visible fill
            rect.X.BaseVal.Value = 60;   // X position
            rect.Y.BaseVal.Value = 20;   // Y position
            rect.Width.BaseVal.Value = 100;   // width > 0
            rect.Height.BaseVal.Value = 50;   // height > 0
            rect.SetAttribute("fill", "green");

            // Apply a matrix that rotates 45° and translates (10,10)
            // matrix(a,b,c,d,e,f) where a=d=cos45, b=sin45, c=-sin45, e=10, f=10
            rect.SetAttribute(
                "transform",
                "matrix(0.70710678,0.70710678,-0.70710678,0.70710678,10,10)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
