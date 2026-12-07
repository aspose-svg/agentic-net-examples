// Task: Combine multiple path segments on the same PathBuilder by chaining fluent commands; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        using (SVGDocument document = new SVGDocument())
        {
            // Create the <svg> root element.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .Build(document.FirstChild as SVGSVGElement);

            // Build the path data with PathBuilder, chaining multiple segments.
            PathBuilder pathBuilder = new PathBuilder()
                .M(20, 20)
                .L(180, 20)
                .M(20, 40)
                .L(180, 40)
                .M(20, 60)
                .C(60, 100, 140, 100, 180, 60)
                .Z();

            string d = pathBuilder.Build();

            // Create a <path> element, assign the generated 'd' attribute using the fluent D method, and style it.
            SVGPathElement pathElement = new SVGPathElementBuilder()
                .D(p => p.AddPathSegment(d))
                .Fill(Color.LightGreen)
                .Stroke(Color.DarkGreen)
                .StrokeWidth(2)
                .Build(document);

            // Attach the path to the SVG root.
            svg.AppendChild(pathElement);

            // Save the SVG file.
            document.Save("combined-path.svg");
        }
    }
}
