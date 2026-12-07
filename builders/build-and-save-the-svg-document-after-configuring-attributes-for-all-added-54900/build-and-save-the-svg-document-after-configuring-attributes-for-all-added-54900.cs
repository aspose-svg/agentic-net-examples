// Task: Build and Save the SVG document after configuring attributes for all added elements using lambdas;
//       use element-builder Build(document), attach returned children to the SVG root, and save the
//       document.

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
            // Build the root <svg> element
            SVGSVGElement svgRoot = new SVGSVGElementBuilder()
                .Width(400)
                .Height(300)
                .Build(document.RootElement);

            // Build a group containing a rectangle, a circle, and a line
            var group = new SVGGElementBuilder()
                .AddRect(r => r
                    .Rect(10, 10, 100, 50)
                    .Fill(Color.Blue)
                    .Stroke(Color.Black)
                    .StrokeWidth(2))
                .AddCircle(c => c
                    .Cx(200).Cy(150).R(40)
                    .Fill(Color.Red)
                    .Stroke(Color.Black)
                    .StrokeWidth(2))
                .AddLine(l => l
                    .X1(0).Y1(0).X2(400).Y2(300)
                    .Stroke(Color.Green)
                    .StrokeWidth(3))
                .Build(document);

            // Attach the group to the root <svg> element
            svgRoot.AppendChild(group);

            // Save the SVG document
            const string outputPath = "output.svg";
            document.Save(outputPath);
        }
    }
}
