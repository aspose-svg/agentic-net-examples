// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply rotation
//       matrix for 60 degrees around origin via SetAttribute, then save; attach the rectangle to the SVG
//       root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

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
            SVGSVGElement svgRoot = document.RootElement;

            // Define a canvas large enough to show negative coordinates after rotation
            svgRoot.SetAttribute("width", "400");
            svgRoot.SetAttribute("height", "400");
            svgRoot.SetAttribute("viewBox", "-200 -200 400 400");

            // Create a rectangle with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 0;          // X position
            rect.Y.BaseVal.Value = 0;          // Y position
            rect.Width.BaseVal.Value = 120;    // Width > 0
            rect.Height.BaseVal.Value = 80;    // Height > 0
            rect.SetAttribute("fill", "orange"); // Visible fill colour

            // Apply a rotation matrix of 60° around the origin (0,0)
            // matrix(cosθ, sinθ, -sinθ, cosθ, 0, 0)
            string matrix = "matrix(0.5,0.8660254,-0.8660254,0.5,0,0)";
            rect.SetAttribute("transform", matrix);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputFile = "rotated-rect.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
