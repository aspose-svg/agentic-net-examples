// Task: Combine a Q segment with a L to form a smooth corner shape; assign PathBuilder.Build() to a path d
//       attribute, attach the path to the SVG root, and save SVG.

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
            // Build the path data: Move to (50,50), quadratic curve to (90,50) with control point (70,30), then line to (120,80)
            PathBuilder builder = new PathBuilder();
            builder.M(50, 50)
                   .Q(70, 30, 90, 50)
                   .L(120, 80);
            string pathData = builder.Build();

            // Create the <svg> root and add a <path> element with the generated data
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .SetAttribute("d", pathData)   // assign the built path data
                    .Stroke(Color.Black)           // outline color
                    .StrokeWidth(2))               // outline thickness
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
