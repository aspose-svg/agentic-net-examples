// Task: Construct a circle approximation path using multiple C segments for smooth curvature; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Parameters for the circle approximation
        double cx = 100, cy = 100, r = 50;
        double k = 0.5522847498 * r; // control point offset for a cubic‑bezier circle

        // Build the path data using cubic Bezier segments (C commands)
        var pb = new PathBuilder()
            .M(cx + r, cy)                                            // start at (150,100)
            .C(cx + r, cy + k, cx + k, cy + r, cx, cy + r)           // right → top
            .C(cx - k, cy + r, cx - r, cy + k, cx - r, cy)           // top → left
            .C(cx - r, cy - k, cx - k, cy - r, cx, cy - r)           // left → bottom
            .C(cx + k, cy - r, cx + r, cy - k, cx + r, cy)           // bottom → right
            .Z();                                                     // close the path

        // Convert the builder commands to a single SVG path string
        string d = pb.Build();

        // Create a new SVG document and add the path to the root <svg> element
        using (var document = new SVGDocument())
        {
            new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(dSeg => dSeg.AddPathSegment(d))   // assign the built path data
                    .Stroke(Color.Black)                // outline colour
                    .StrokeWidth(2))                     // line thickness
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            document.Save("circle-approx.svg");
        }

        Console.WriteLine("Saved circle-approx.svg");
    }
}
