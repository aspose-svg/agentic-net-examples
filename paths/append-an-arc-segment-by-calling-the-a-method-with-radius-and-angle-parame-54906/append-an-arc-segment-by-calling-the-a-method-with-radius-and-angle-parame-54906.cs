// Task: Append an Arc segment by calling the A method with radius and angle parameters; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Build a path that consists of a move command followed by an elliptical arc.
        var pathBuilder = new PathBuilder()
            .M(100, 100)                                 // Move to start point
            .A(50, 50, 0, false, true, 150, 150)        // Arc with radii 50,50 to (150,150)
            .Z();                                        // Close the path (optional)

        // Convert the builder commands to a path data string.
        string d = pathBuilder.Build();

        // Create a new SVG document and add the path to its root element.
        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(dBuilder => dBuilder.AddPathSegment(d)) // Assign the built path data
                    .Stroke(Color.Black)                       // Make the arc visible
                )
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG.
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
