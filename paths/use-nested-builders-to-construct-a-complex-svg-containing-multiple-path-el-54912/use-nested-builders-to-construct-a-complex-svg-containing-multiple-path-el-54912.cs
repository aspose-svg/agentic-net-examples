// Task: Use nested builders to construct a complex SVG containing multiple <path> elements; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Build the <svg> root element.
            var svgRoot = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .ViewBox(0, 0, 400, 300)
                .Build(document.RootElement); // Build into the document.

            // ----- First path – a filled triangle -----
            var triangleBuilder = new PathBuilder()
                .M(50, 250)
                .L(200, 50)
                .L(350, 250)
                .Z();
            string trianglePathData = triangleBuilder.Build();

            var trianglePath = new SVGPathElementBuilder()
                .D(d => d.AddPathSegment(trianglePathData))
                .Fill(Color.LightBlue)
                .Stroke(Color.DarkBlue)
                .StrokeWidth(2)
                .Build(document);
            svgRoot.AppendChild(trianglePath);

            // ----- Second path – a cubic Bézier curve -----
            var curveBuilder = new PathBuilder()
                .M(100, 150)
                .C(150, 50, 250, 250, 300, 150);
            string curvePathData = curveBuilder.Build();

            var curvePath = new SVGPathElementBuilder()
                .D(d => d.AddPathSegment(curvePathData))
                .Stroke(Color.Red)
                .StrokeWidth(3)
                .Build(document);
            svgRoot.AppendChild(curvePath);

            // ----- Third path – an elliptical arc -----
            var arcBuilder = new PathBuilder()
                .M(200, 200)
                .A(50, 50, 0, false, true, 250, 250);
            string arcPathData = arcBuilder.Build();

            var arcPath = new SVGPathElementBuilder()
                .D(d => d.AddPathSegment(arcPathData))
                .Fill(Color.Yellow)
                .Stroke(Color.Orange)
                .StrokeWidth(1)
                .Build(document);
            svgRoot.AppendChild(arcPath);

            // Save the resulting SVG file.
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
