// Task: Build an SVG document that includes a text element following a custom path; assign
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
            // Build custom path data with PathBuilder
            var pathBuilder = new PathBuilder();
            // Example: a simple cubic Bézier curve
            pathBuilder.M(50, 150).C(150, 50, 250, 250, 350, 150);
            string pathData = pathBuilder.Build();

            // Build the <svg> root, add the path and a text that follows it
            var svg = new SVGSVGElementBuilder()
                .Width(400).Height(200).ViewBox(0, 0, 400, 200)

                // Add the custom path; set its 'd' attribute using the built string
                .AddPath(p => p
                    .Id("myPath")
                    .Stroke(Color.Black)
                    .Fill(f => f.None())
                    .SetAttribute("d", pathData))

                // Add a <text> element with a <textPath> referencing the path above
                .AddText(t => t
                    .FontSize(24).Fill(Color.Blue)
                    .AddTextPath(tp => tp
                        .Href("#myPath")
                        .AddContent("Hello along path")))

                // Build the SVG element into the document's root
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
