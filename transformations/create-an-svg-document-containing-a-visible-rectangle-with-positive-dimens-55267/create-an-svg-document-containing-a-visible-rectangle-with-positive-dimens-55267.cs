// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply matrix transformation via SetAttribute on the rectangle's transform
//       attribute, then save; attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Namespace for SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 30;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Set a fill colour so the rectangle is visible
            rect.SetAttribute("fill", "green");

            // Apply a matrix transformation (translate by 50,30) via SetAttribute
            rect.SetAttribute("transform", "matrix(1,0,0,1,50,30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
