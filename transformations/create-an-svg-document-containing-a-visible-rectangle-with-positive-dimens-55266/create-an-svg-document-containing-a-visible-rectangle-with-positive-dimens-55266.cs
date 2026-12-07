// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply matrix transformation via SetAttribute, then save; attach the rectangle to
//       the SVG root and save a local SVG file.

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

            // Namespace for SVG elements
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;      // x position
            rect.Y.BaseVal.Value = 20;      // y position
            rect.Width.BaseVal.Value = 200; // width
            rect.Height.BaseVal.Value = 100; // height

            // Make the rectangle visible
            rect.SetAttribute("fill", "green");

            // Apply a matrix transformation (translate by 50,30)
            string matrixTransform = "matrix(1,0,0,1,50,30)";
            rect.SetAttribute("transform", matrixTransform);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
