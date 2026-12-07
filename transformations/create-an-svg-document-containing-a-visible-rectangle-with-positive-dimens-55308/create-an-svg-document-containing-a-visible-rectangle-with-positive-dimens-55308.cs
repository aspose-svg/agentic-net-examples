// Task: Create an SVG document containing a visible rectangle with positive dimensions, set transform
//       attribute with only matrix function via SetAttribute, then save; attach the rectangle to the SVG
//       root and save a local SVG file.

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

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Set a fill colour
            rect.SetAttribute("fill", "green");

            // Build a transformation matrix (translate 30,20) and set it via SetAttribute
            SVGMatrix matrix = svgRoot.CreateSVGMatrix();
            matrix = matrix.Translate(30, 20);
            string transform = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";
            rect.SetAttribute("transform", transform);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
