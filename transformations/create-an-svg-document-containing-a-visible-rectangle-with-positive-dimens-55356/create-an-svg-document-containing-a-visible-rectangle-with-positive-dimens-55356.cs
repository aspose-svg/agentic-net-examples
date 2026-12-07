// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply matrix with
//       rotation 45 and translation 10 10 via SetAttribute, then save; attach the rectangle to the SVG root
//       and save a local SVG file.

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

            const string svgNs = "http://www.w3.org/2000/svg";

            // Create a visible rectangle with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.X.BaseVal.Value = 40;   // positioned to stay visible after transform
            rect.Y.BaseVal.Value = 0;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;
            rect.SetAttribute("fill", "red");

            // Attach the rectangle to the SVG root before applying its transform
            svgRoot.AppendChild(rect);

            // Build a transformation matrix: rotate 45° then translate (10,10)
            SVGMatrix matrix = svgRoot.CreateSVGMatrix(); // identity matrix
            matrix = matrix.Rotate(45);                  // rotate 45 degrees about the origin
            matrix = matrix.Translate(10, 10);           // then translate

            // Apply the matrix via the "transform" attribute using SetAttribute
            string transform = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";
            rect.SetAttribute("transform", transform);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
