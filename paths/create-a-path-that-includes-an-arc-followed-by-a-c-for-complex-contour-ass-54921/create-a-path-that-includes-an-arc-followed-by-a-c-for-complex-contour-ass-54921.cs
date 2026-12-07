// Task: Create a path that includes an Arc followed by a C for complex contour; assign PathBuilder.Build()
//       to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build the path data: move → arc → cubic Bézier → close.
        var pb = new PathBuilder()
            .M(50, 150)                                 // Move to start point
            .A(50, 50, 0, false, true, 150, 150)       // Arc to (150,150)
            .C(150, 120, 120, 50, 50, 50)               // Cubic Bézier curve
            .Z();                                       // Close path

        string pathData = pb.Build(); // Get the SVG path string.

        // Create a new SVG document and add the path to the root <svg>.
        using (var document = new SVGDocument())
        {
            // Build the <svg> element with size and viewBox, then add the <path>.
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200).ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(d => d.AddPathSegment(pathData)) // Assign the built path data.
                    .Fill(Color.LightGray)              // Fill colour (optional).
                    .Stroke(Color.Black)                // Stroke colour.
                    .StrokeWidth(2))                    // Stroke thickness.
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file in the current working directory.
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
