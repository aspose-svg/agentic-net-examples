// Task: Produce an SVG document containing a textPath linking a <text> element to a triangular path; assign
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
        using (SVGDocument document = new SVGDocument())
        {
            // Build the triangular path data using PathBuilder
            var pathBuilder = new PathBuilder()
                .M(100, 100)   // Move to first vertex
                .L(300, 100)   // Line to second vertex
                .L(200, 300)   // Line to third vertex
                .Z();           // Close the path
            string trianglePathData = pathBuilder.Build();

            // Build the <svg> root element and add the path and textPath
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(400)
                .ViewBox(0, 0, 400, 400)

                // Add the triangular <path> element (id = triPath)
                .AddPath(p => p
                    .Id("triPath")
                    .Fill(f => f.None())          // No fill
                    .Stroke(Color.Black)          // Black stroke
                    .D(d => d.AddPathSegment(trianglePathData))
                )

                // Add a <text> element with a <textPath> that references the triangle
                .AddText(t => t
                    .FontSize(24)                 // Font size (ensures text is below top)
                    .Fill(Color.Blue)             // Text color
                    .AddTextPath(tp => tp
                        .Href("#triPath")         // Reference the path by id
                        .AddContent("Text on Triangle")
                    )
                )
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
