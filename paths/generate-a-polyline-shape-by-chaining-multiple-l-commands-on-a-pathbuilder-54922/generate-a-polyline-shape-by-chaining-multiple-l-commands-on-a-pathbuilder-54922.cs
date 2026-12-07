// Task: Generate a polyline shape by chaining multiple L commands on a PathBuilder; assign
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
            // Build the <svg> root element, add a <path> built from a PathBuilder,
            // and attach it to the document root.
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)               // canvas size
                .ViewBox(0, 0, 200, 200)              // coordinate system
                .AddPath(p => p
                    .D(d =>
                    {
                        // Create a polyline using multiple L commands
                        var pb = new PathBuilder()
                            .M(20, 20)   // move to start
                            .L(180, 20)  // line to right
                            .L(180, 180) // line down
                            .L(20, 180); // line left
                        string pathData = pb.Build(); // get the path string
                        d.AddPathSegment(pathData);   // assign to the d attribute
                    })
                    .Stroke(Color.Blue)               // visible stroke
                    .Fill(Color.Transparent))         // no fill
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
