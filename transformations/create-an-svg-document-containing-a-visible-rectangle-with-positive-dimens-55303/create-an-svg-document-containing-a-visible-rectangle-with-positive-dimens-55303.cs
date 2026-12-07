// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply complex matrix
//       "0.866 0.5 -0.5 0.866 0 0" via SetAttribute on the rectangle's transform attribute, then save;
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

            // Create a <rect> element in the SVG namespace
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");

            // Set position and positive dimensions
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply the complex transformation matrix via SetAttribute
            rect.SetAttribute("transform", "matrix(0.866,0.5,-0.5,0.866,0,0)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
