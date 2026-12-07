// Task: Use Builder API to build rectangle, then apply matrix transformation via SetAttribute on the
//       rectangle's transform attribute, then save; attach the rectangle to the SVG root and save a local
//       SVG file.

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
                .Width(100).Height(100)    // size
                .Fill(Color.Blue)          // fill color
                .Build(document);          // creates the element

            // Attach the rectangle to the root element
            svgRoot.AppendChild(rect);

            // Create a transformation matrix (translate by 150, 50)
            SVGMatrix matrix = svgRoot.CreateSVGMatrix().Translate(150, 50);

            // Build the matrix attribute string
            string transformAttr = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";

            // Apply the matrix transformation via SetAttribute on the rectangle
            rect.SetAttribute("transform", transformAttr);

            // Save the SVG to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
