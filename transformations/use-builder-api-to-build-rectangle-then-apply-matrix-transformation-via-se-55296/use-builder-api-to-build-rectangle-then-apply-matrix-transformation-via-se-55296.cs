// Task: Use Builder API to build rectangle, then apply matrix transformation via SetAttribute, then save;
//       attach the rectangle to the SVG root and save a local SVG file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;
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

            // Build a rectangle using the Builder API
            SVGRectElement rect = new SVGRectElementBuilder()
                .X(50).Y(50)               // position
                .Width(120).Height(80)     // size
                .Fill(Color.Blue)          // fill color
                .Build(document);          // create the element

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Obtain the current transformation matrix of the rectangle
            SVGMatrix matrix = rect.GetCTM();

            // Apply a translation of (150, 50) via the matrix
            matrix = matrix.Translate(150, 50);

            // Build the transform attribute string in matrix notation
            string transformAttr = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";

            // Set the transform attribute using SetAttribute
            rect.SetAttribute("transform", transformAttr);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
