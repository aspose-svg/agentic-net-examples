// Task: Demonstrate fluent chaining of M, C, and Z in an SVG file; assign PathBuilder.Build() to a path d
//       attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the path data using PathBuilder
            var pathBuilder = new PathBuilder()
                .M(50, 150)                     // Move to start point
                .C(50, 50, 150, 50, 150, 150)   // Cubic Bézier curve
                .Z();                            // Close the path

            string dAttribute = pathBuilder.Build();

            // Build the <svg> root and add a <path> element using the generated 'd' attribute
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // Canvas size
                .ViewBox(0, 0, 200, 200)                    // Coordinate system
                .AddPath(p => p
                    .D(d => d.AddPathSegment(dAttribute))   // Assign the built path data
                    .Fill(Color.Teal))                      // Fill colour
                .Build(document.RootElement);               // Attach to document

            // Save the resulting SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
