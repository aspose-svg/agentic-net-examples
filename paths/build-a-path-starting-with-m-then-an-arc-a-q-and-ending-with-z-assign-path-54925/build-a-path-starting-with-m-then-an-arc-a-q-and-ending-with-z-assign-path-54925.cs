// Task: Build a path starting with M, then an Arc, a Q, and ending with Z; assign PathBuilder.Build() to a
//       path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build the path data: Move, Arc, Quadratic Bezier, Close.
        var pathBuilder = new PathBuilder();
        pathBuilder
            .M(50, 50)                                 // Move to (50,50)
            .A(30, 30, 0, true, false, 80, 80)        // Arc to (80,80)
            .Q(90, 20, 120, 120)                       // Quadratic curve
            .Z();                                      // Close path
        string d = pathBuilder.Build();               // Get the path string

        // Create an SVG document and add the path to the root.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> element and attach a <path> with the generated data.
            new SVGSVGElementBuilder()
                .Width(200).Height(200).ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .SetAttribute("d", d)            // Assign the path data
                    .Fill(Color.LightSeaGreen))       // Optional fill colour
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
