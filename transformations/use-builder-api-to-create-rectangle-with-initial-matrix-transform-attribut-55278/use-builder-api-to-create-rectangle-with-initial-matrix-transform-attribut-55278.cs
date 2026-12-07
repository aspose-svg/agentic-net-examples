// Task: Use Builder API to create rectangle with initial matrix transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Build a <rect> element with position, size, fill and an initial matrix transform
            var rectBuilder = new SVGRectElementBuilder()
                .X(50)
                .Y(30)
                .Width(150)
                .Height(80)
                .Fill(Color.Blue)
                .Transform(t => t.Matrix(1, 0, 0, 1, 20, 10)); // matrix transform (identity + translation)

            SVGRectElement rect = rectBuilder.Build(document); // Create the element in the document

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
