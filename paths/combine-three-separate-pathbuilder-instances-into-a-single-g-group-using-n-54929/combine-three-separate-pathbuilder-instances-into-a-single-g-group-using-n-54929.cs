// Task: Combine three separate PathBuilder instances into a single <g> group using nested builders; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create three independent PathBuilder instances and build their path data strings.
        var pb1 = new PathBuilder().M(10, 10).L(190, 10).Z();
        var pb2 = new PathBuilder().M(10, 50).L(190, 50).Z();
        var pb3 = new PathBuilder().M(10, 90).L(190, 90).Z();

        string d1 = pb1.Build(); // "M10 10 L190 10 Z"
        string d2 = pb2.Build(); // "M10 50 L190 50 Z"
        string d3 = pb3.Build(); // "M10 90 L190 90 Z"

        // Create a new SVG document and build the SVG structure.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> root, add a <g> group, and inside the group add three <path> elements
            // using the previously built path data strings.
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(120).ViewBox(0, 0, 200, 120)
                .AddG(g => g
                    .AddPath(p => p
                        .D(d => d.AddPathSegment(d1))   // first path
                        .Stroke(Color.Red))
                    .AddPath(p => p
                        .D(d => d.AddPathSegment(d2))   // second path
                        .Stroke(Color.Green))
                    .AddPath(p => p
                        .D(d => d.AddPathSegment(d3))   // third path
                        .Stroke(Color.Blue))
                )
                // Attach the built <svg> element to the document.
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
