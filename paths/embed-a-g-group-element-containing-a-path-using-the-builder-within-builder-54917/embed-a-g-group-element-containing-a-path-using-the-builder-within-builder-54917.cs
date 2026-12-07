// Task: Embed a <g> group element containing a path using the Builder‑within‑builder pattern; assign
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
            // Build path data using PathBuilder (a builder‑within‑builder)
            var pathBuilder = new PathBuilder()
                .M(50, 50)   // move to (50,50)
                .L(150, 50)  // line to (150,50)
                .L(150, 150) // line to (150,150)
                .L(50, 150)  // line to (50,150)
                .Z();         // close path
            string pathData = pathBuilder.Build();

            // Build the <svg> root, a <g> group, and a <path> that uses the built data
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)

                .AddG(g => g
                    .AddPath(p => p
                        // Assign the path data string to the 'd' attribute
                        .D(d => d.AddPathSegment(pathData))
                        // Make the path visible
                        .Stroke(Color.Blue)
                        .Fill(f => f.None())
                    )
                )
                // Build the SVG element into the document's root
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
