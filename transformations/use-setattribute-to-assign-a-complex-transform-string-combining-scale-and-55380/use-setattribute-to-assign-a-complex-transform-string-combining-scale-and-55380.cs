// Task: Use SetAttribute() to assign a complex transform string combining scale and matrix to the <svg>
//       element; load or create the SVG document, apply the change to an attached shape, and save a local
//       SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Add a simple rectangle shape to the document.
            const string SvgNs = "http://www.w3.org/2000/svg";
            var rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");
            rect.SetAttribute("x", "50");
            rect.SetAttribute("y", "30");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            svgRoot.AppendChild(rect);

            // Build a complex transform string that combines a scale and a matrix.
            // Example: first scale by 1.5, then apply a translation matrix (30,40).
            string complexTransform = "scale(1.5) matrix(1,0,0,1,30,40)";

            // Assign the transform attribute to the root <svg> element using SetAttribute.
            svgRoot.SetAttribute("transform", complexTransform);

            // Save the modified SVG to a local file.
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
