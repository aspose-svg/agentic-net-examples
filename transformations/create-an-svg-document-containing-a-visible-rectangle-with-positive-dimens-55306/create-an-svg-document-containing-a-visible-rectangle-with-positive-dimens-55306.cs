// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply matrix that
//       includes translation and scaling via SetAttribute, then save; attach the rectangle to the SVG root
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
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive size and a fill color
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 20;      // x position
            rect.Y.BaseVal.Value = 30;      // y position
            rect.Width.BaseVal.Value = 200; // width > 0
            rect.Height.BaseVal.Value = 100; // height > 0
            rect.SetAttribute("fill", "green");

            // Build a transformation matrix that scales and then translates the rectangle
            SVGMatrix matrix = svgRoot.CreateSVGMatrix(); // identity matrix
            matrix = matrix.Scale(1.5f);                  // uniform scaling (150%)
            matrix = matrix.Translate(50, 40);            // translation

            // Convert the matrix to the SVG 'transform' attribute string
            string transformAttr = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";
            rect.SetAttribute("transform", transformAttr); // apply the matrix via SetAttribute

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
