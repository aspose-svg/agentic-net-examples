// Task: Build the SVG document after chaining multiple element builders and save the final output; use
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
            // Get the root <svg> element that is automatically created.
            var svgRoot = document.RootElement;

            // Build a <g> (group) element and attach it to the root.
            var group = new SVGGElementBuilder()
                .Id("myGroup")
                .Transform(t => t.Translate(50, 50)) // move the group
                .Build(document);
            svgRoot.AppendChild(group);

            // Build a <rect> element and attach it to the group.
            var rect = new SVGRectElementBuilder()
                .Id("myRect")
                .Rect(0, 0, 100, 50)          // x, y, width, height
                .Fill(Color.Blue)              // fill color
                .Stroke(Color.Black)           // stroke color
                .StrokeWidth(2)                // stroke width
                .Build(document);
            group.AppendChild(rect);

            // Build a <circle> element and attach it to the group.
            var circle = new SVGCircleElementBuilder()
                .Id("myCircle")
                .Cx(150).Cy(75).R(30)          // center x, center y, radius
                .Fill(Color.Red)               // fill color
                .Build(document);
            group.AppendChild(circle);

            // Save the resulting SVG to a file in the working directory.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
