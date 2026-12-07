// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, combine translate and rotate in transform attribute via SetAttribute, then save;
//       attach the rectangle to the SVG root and save a local SVG file.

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
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 100;

            // Set a visible fill colour (different from default)
            rect.SetAttribute("fill", "green");

            // Combine translate and rotate in a single transform attribute
            // Rotate around the rectangle's centre (100,100) then translate right by 50 units
            rect.SetAttribute("transform", "rotate(45,100,100) translate(50,0)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            // Inform the user
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
