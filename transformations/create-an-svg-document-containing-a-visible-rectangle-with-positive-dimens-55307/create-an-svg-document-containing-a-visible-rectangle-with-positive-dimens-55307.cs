// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply matrix that
//       includes rotation and skew via SetAttribute on the rectangle's transform attribute, then save;
//       attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 100;

            // Give the rectangle a visible fill
            rect.SetAttribute("fill", "orange");

            // Build a transformation matrix: rotate 30° then skew X by 20°
            SVGMatrix matrix = svgRoot.CreateSVGMatrix();          // identity matrix
            matrix = matrix.Rotate(30).SkewX(20);                  // apply rotation and skew

            // Convert matrix to the SVG 'matrix(a,b,c,d,e,f)' string
            string transformValue = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";

            // Apply the transform via SetAttribute as required
            rect.SetAttribute("transform", transformValue);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
