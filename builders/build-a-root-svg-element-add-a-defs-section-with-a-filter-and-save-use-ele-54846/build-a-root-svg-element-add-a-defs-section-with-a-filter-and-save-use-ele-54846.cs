// Task: Build a root <svg> element, add a defs section with a filter, and save; use element-builder
//       Build(document), attach returned children to the SVG root, and save the document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element, set its size and add a <defs> section
            // containing a filter with the id "myFilter" and a Gaussian blur primitive.
            var svgRoot = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .AddDefs(d => d
                    .AddFilter(f => f
                        .Id("myFilter")
                        .AddFeGaussianBlur(b => b.StdDeviation(3, 3))))
                .Build(document.RootElement);

            // Build a simple <circle> element.
            var circle = new SVGCircleElementBuilder()
                .Cx(100).Cy(100).R(50)
                .Fill(Paint.None)
                .Stroke(Color.Blue)
                .StrokeWidth(2)
                .Build(document);

            // Append the circle to the root <svg> element.
            svgRoot.AppendChild(circle);

            // Save the SVG document.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
