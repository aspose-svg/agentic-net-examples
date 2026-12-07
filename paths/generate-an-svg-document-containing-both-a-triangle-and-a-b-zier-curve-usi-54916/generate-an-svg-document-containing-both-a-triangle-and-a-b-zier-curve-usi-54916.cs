// Task: Generate an SVG document containing both a triangle and a Bézier curve using separate PathBuilders;
//       assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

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
            // Build the root <svg> element (size 400x300)
            var svgBuilder = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .ViewBox(0, 0, 400, 300);

            // ----- Triangle path -----
            // Use a PathBuilder to create the triangle geometry
            var trianglePathBuilder = new PathBuilder()
                .M(50, 250)   // move to first vertex
                .L(200, 50)   // line to second vertex
                .L(350, 250)  // line to third vertex
                .Z();          // close the path
            string trianglePathData = trianglePathBuilder.Build();

            // Add the triangle <path> element to the SVG
            svgBuilder.AddPath(p => p
                .SetAttribute("d", trianglePathData)   // assign the built path data
                .Fill(Color.LightBlue)                // fill colour
                .Stroke(Color.Black)                  // stroke colour
                .StrokeWidth(2));                     // stroke width

            // ----- Bézier curve path -----
            // Use another PathBuilder for a cubic Bézier curve
            var bezierPathBuilder = new PathBuilder()
                .M(50, 150)                     // start point
                .C(150, 50, 250, 250, 350, 150) // cubic Bézier control points and end point
                .Z();                           // optional close (keeps the curve open if omitted)
            string bezierPathData = bezierPathBuilder.Build();

            // Add the Bézier curve <path> element to the SVG
            svgBuilder.AddPath(p => p
                .SetAttribute("d", bezierPathData) // assign the built path data
                .Fill(Paint.None)                  // no fill
                .Stroke(Color.Red)                 // stroke colour
                .StrokeWidth(2));                  // stroke width

            // Build the <svg> element into the document's root
            svgBuilder.Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file in the current working directory
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
