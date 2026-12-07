// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply scale 1.2 0.8
//       then rotation 45 around 25 75 via SetAttribute on the rectangle's transform attribute, then save;
//       attach the rectangle to the SVG root and save a local SVG file.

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

            // Create a visible rectangle with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;      // x position
            rect.Y.BaseVal.Value = 20;      // y position
            rect.Width.BaseVal.Value = 150; // width > 0
            rect.Height.BaseVal.Value = 80; // height > 0
            rect.SetAttribute("fill", "green"); // make it visible

            // Apply scale then rotation via the transform attribute using SetAttribute
            rect.SetAttribute("transform", "scale(1.2,0.8) rotate(45,25,75)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
