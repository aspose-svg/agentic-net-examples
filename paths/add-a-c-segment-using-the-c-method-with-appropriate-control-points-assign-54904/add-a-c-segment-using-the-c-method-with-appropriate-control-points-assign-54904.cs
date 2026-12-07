// Task: Add a C segment using the C method with appropriate control points; assign PathBuilder.Build() to a
//       path d attribute, attach the path to the SVG root, and save SVG.

using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build the path data: move to (20,20), cubic Bézier curve, then close.
        var pathBuilder = new PathBuilder()
            .M(20, 20)
            .C(40, 10, 60, 30, 80, 20)
            .Z();

        // Convert the built commands to a string for the 'd' attribute.
        string d = pathBuilder.Build();

        // Create a new SVG document and add a <path> element that uses the built data.
        using (var document = new SVGDocument())
        {
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(pb => pb.AddPathSegment(d))   // assign the generated path data
                    .Fill(f => f.None())            // no fill
                    .Stroke(Color.Black))           // black stroke
                .Build(document.RootElement);                    // build the <svg> element into the document

            // Save the resulting SVG file.
            document.Save("output.svg");
        }
    }
}
