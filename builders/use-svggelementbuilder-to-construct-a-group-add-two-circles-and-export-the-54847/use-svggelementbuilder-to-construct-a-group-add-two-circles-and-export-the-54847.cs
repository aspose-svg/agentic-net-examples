// Task: Use SVGGElementBuilder to construct a group, add two circles, and export the SVG; use element-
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
            // Build the root <svg> element (required for a valid SVG file)
            var svgRoot = new SVGSVGElementBuilder()
                .Width(200).Height(200)          // set canvas size
                .Build(document.RootElement);                // add to the document

            // Build a <g> (group) element using SVGGElementBuilder
            var group = new SVGGElementBuilder()
                .Id("myGroup")                    // optional identifier
                .Build(document);                 // create the group element

            // Build the first <circle> element
            var circle1 = new SVGCircleElementBuilder()
                .Cx(60).Cy(100).R(40)            // position and radius
                .Fill(Paint.None)                // no fill
                .Stroke(Color.Red)               // red stroke
                .StrokeWidth(2)                  // stroke thickness
                .Build(document);                // create the circle

            // Build the second <circle> element
            var circle2 = new SVGCircleElementBuilder()
                .Cx(140).Cy(100).R(40)
                .Fill(Paint.None)
                .Stroke(Color.Blue)
                .StrokeWidth(2)
                .Build(document);

            // Append the circles to the group
            group.AppendChild(circle1);
            group.AppendChild(circle2);

            // Append the group to the root <svg> element
            svgRoot.AppendChild(group);

            // Save the SVG document to a file in the working directory
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
