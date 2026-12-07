// Task: Create a compound shape by combining a C curve and an Arc segment; assign PathBuilder.Build() to a
//       path d attribute, attach the path to the SVG root, and save SVG.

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
            // Build the <svg> root element (500×300 canvas with a viewBox)
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(500).Height(300)
                .ViewBox(0, 0, 500, 300)

                // Add a <path> element whose geometry is built with PathBuilder
                .AddPath(p =>
                {
                    // Construct the path data: move, cubic Bezier curve, then an elliptical arc
                    var builder = new PathBuilder()
                        .M(100, 150)                         // Move to start point
                        .C(150, 50, 250, 250, 300, 150)      // Cubic Bezier curve (C command)
                        .A(80, 80, 0, false, true, 400, 150); // Elliptical arc (A command)

                    // Get the final path string
                    string d = builder.Build();

                    // Assign the generated path data to the 'd' attribute
                    p.SetAttribute("d", d)

                     // Optional styling so the shape is visible
                     .Fill(Color.LightSeaGreen)
                     .Stroke(Color.Black)
                     .StrokeWidth(2);
                })
                .Build(document.RootElement);

            // Save the SVG file in the current working directory
            const string outputFile = "compound-path.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
