// Task: Use the fluent Builder API to instantiate a new SVG document, add elements, and Save it; use
//       element-builder Build(document), attach returned children to the SVG root, and save the document.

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
            // Build the root <svg> element and attach it to the document.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400)
                .Height(300)
                .Build(document.RootElement);

            // Build a red circle and add it to the root.
            var circle = new SVGCircleElementBuilder()
                .Cx(200).Cy(150).R(80)
                .Fill(Color.Red)
                .Stroke(Color.Black).StrokeWidth(2)
                .Build(document);
            svg.AppendChild(circle);

            // Build a green rectangle and add it to the root.
            var rect = new SVGRectElementBuilder()
                .X(50).Y(50).Width(120).Height(80)
                .Fill(Color.Green)
                .Stroke(Color.Black).StrokeWidth(1)
                .Build(document);
            svg.AppendChild(rect);

            // Save the SVG document to a file in the working directory.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
