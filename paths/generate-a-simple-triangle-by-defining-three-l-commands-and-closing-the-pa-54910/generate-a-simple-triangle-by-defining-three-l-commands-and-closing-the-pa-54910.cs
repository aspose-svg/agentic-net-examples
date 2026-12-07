// Task: Generate a simple triangle by defining three L commands and closing the path; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Build the triangle path data: move to a point, draw three lines and close.
        var pathBuilder = new PathBuilder()
            .M(50, 150)   // start point
            .L(150, 150)  // first side
            .L(100, 50)   // second side
            .Z();          // close the path (third side)

        string d = pathBuilder.Build(); // SVG path data string

        // Create a new SVG document and add the path to its root.
        using (var document = new SVGDocument())
        {
            // Build the <svg> element and attach a <path> that uses the generated data.
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(x => x.AddPathSegment(d)) // assign the built path data
                    .Fill(Color.Teal))           // give the triangle a fill colour
                .Build(document.FirstChild as SVGSVGElement); // attach to the document root

            // Save the resulting SVG file.
            document.Save("triangle.svg");
            Console.WriteLine("Saved triangle.svg");
        }
    }
}
