// Task: Chain builder calls to create nested groups of elements, then Build and Save the SVG; use element-
//       builder Build(document), attach returned children to the SVG root, and save the document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element with nested groups and a circle inside the inner group
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddG(g => g
                    .Id("outerGroup")
                    .AddG(inner => inner
                        .Id("innerGroup")
                        .AddCircle(c => c
                            .Cx(200).Cy(150).R(80)
                            .Fill(Color.Green)
                            .Stroke(Color.Black)
                            .StrokeWidth(2))))
                .Build(document.FirstChild as SVGSVGElement);

            // Build a separate rectangle element using its builder and attach it to the root <svg>
            var rect = new SVGRectElementBuilder()
                .Rect(50, 50, 120, 80)
                .Fill(Color.Orange)
                .Stroke(Color.Black)
                .StrokeWidth(1)
                .Build(document);
            svg.AppendChild(rect);

            // Save the resulting SVG file
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
