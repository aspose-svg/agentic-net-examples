// Task: Use L to draw straight lines from the current point to specified coordinates; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (var document = new SVGDocument())
        {
            // Build path data: move to (10,10) then draw two straight lines
            var pathBuilder = new PathBuilder()
                .M(10, 10)   // Move to start point
                .L(200, 10)  // Line to (200,10)
                .L(200, 100); // Line to (200,100)

            // Get the SVG path data string
            string pathData = pathBuilder.Build();

            // Create the <svg> root element and add the path built from the string
            var svg = new SVGSVGElementBuilder()
                .Width(300).Height(200)               // Canvas size
                .ViewBox(0, 0, 300, 200)              // ViewBox
                .AddPath(p => p
                    .D(d => d.AddPathSegment(pathData)) // Assign the built path data
                    .Stroke(Color.Black)                // Make the line visible
                    .StrokeWidth(2))                    // Optional line thickness
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
