// Task: Build the document after modifying multiple existing elements with their respective builders and
//       save; use element-builder Build(document), attach returned children to the SVG root, and save the
//       document.

using System;
using System.Linq;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file.
        using (var document = new SVGDocument("input.svg"))
        {
            // Reference to the root <svg> element.
            var svgRoot = document.RootElement;

            // ----- Modify several existing elements -----
            // Modify the first <circle> element.
            var circle = document.GetElementsByTagName("circle")
                                 .FirstOrDefault() as SVGCircleElement;
            if (circle != null)
            {
                new SVGCircleElementBuilder()
                    .Fill(Color.Yellow)
                    .Stroke(Color.Black)
                    .StrokeWidth(2)
                    .Build(circle); // updates the existing element
            }

            // Modify the first <rect> element.
            var rect = document.GetElementsByTagName("rect")
                               .FirstOrDefault() as SVGRectElement;
            if (rect != null)
            {
                new SVGRectElementBuilder()
                    .Fill(Color.LightBlue)
                    .Build(rect);
            }

            // Modify the first <line> element.
            var line = document.GetElementsByTagName("line")
                               .FirstOrDefault() as SVGLineElement;
            if (line != null)
            {
                new SVGLineElementBuilder()
                    .Stroke(Color.Red)
                    .StrokeWidth(3)
                    .Build(line);
            }

            // ----- Create new elements with builders and attach them -----
            // New circle.
            var newCircle = new SVGCircleElementBuilder()
                .Cx(200).Cy(150).R(40)
                .Fill(Color.Purple)
                .Stroke(Color.Black)
                .StrokeWidth(1)
                .Build(document);
            svgRoot.AppendChild(newCircle);

            // New rectangle.
            var newRect = new SVGRectElementBuilder()
                .X(50).Y(50).Width(100).Height(60)
                .Fill(Color.Orange)
                .Stroke(Color.DarkGray)
                .StrokeWidth(2)
                .Build(document);
            svgRoot.AppendChild(newRect);

            // New polyline.
            var newPoly = new SVGPolylineElementBuilder()
                .Points(new double[] { 10, 10, 200, 10, 200, 200 })
                .Stroke(Color.Brown)
                .StrokeWidth(5)
                .Fill(Paint.None)
                .Build(document);
            svgRoot.AppendChild(newPoly);

            // Save the modified document.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
