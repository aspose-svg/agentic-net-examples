// Task: Insert a Q segment using the Q method for smooth curve creation; assign PathBuilder.Build() to a
//       path d attribute, attach the path to the SVG root, and save SVG.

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
            // Build the path data: move to (50,50) then a quadratic Bézier curve
            PathBuilder builder = new PathBuilder()
                .M(50, 50)          // Move to start point
                .Q(80, 20, 120, 50); // Quadratic curve (control point 80,20, end point 120,50)

            // Get the string representation of the path data
            string d = builder.Build();

            // Create the <svg> root element and add a <path> element with the generated data
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)               // Canvas size
                .ViewBox(0, 0, 200, 200)              // ViewBox
                .AddPath(p => p
                    .SetAttribute("d", d)             // Assign the built path data
                    .Fill(Color.Blue)                 // Fill color for visibility
                )
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
