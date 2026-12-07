// Task: Create a PathBuilder within the SVG builder and call M to set the start point; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build path data: a simple triangle.
            var pb = new PathBuilder()
                .M(50, 50)      // Move to start point
                .L(150, 50)     // Line to second point
                .L(100, 150)    // Line to third point
                .Z();           // Close the path
            string d = pb.Build(); // d = "M 50 50 L 150 50 L 100 150 Z"

            // Create the <svg> root and add a <path> element whose 'd' attribute
            // is set to the string produced by PathBuilder.
            new SVGSVGElementBuilder()
                .Width(200).Height(200).ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(dSeg => dSeg.AddPathSegment(d)) // set the d attribute
                    .Fill(Color.Teal))                 // fill makes the shape visible
                .Build(document.RootElement);           // attach to the document root

            // Save the SVG file.
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
