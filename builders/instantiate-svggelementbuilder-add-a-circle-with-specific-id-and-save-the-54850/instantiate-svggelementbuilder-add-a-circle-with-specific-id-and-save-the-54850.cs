// Task: Instantiate SVGGElementBuilder, add a circle with specific ID, and save the SVG; use element-builder
//       Build(document), attach returned children to the SVG root, and save the document.

// Program.cs
using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Build a <g> (group) element with a specific ID
            SVGGElement group = new SVGGElementBuilder()
                .Id("group1")
                .Build(document);

            // Attach the group to the root <svg>
            svgRoot.AppendChild(group);

            // Build a <circle> element with a specific ID and basic geometry
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Id("circle1")
                .Cx(100).Cy(100).R(50)          // position and radius
                .Fill(Paint.None)               // no fill
                .Stroke(Color.Black)            // black stroke
                .StrokeWidth(2)                 // stroke width
                .Build(document);

            // Attach the circle to the previously created group
            group.AppendChild(circle);

            // Save the SVG document to a file in the working directory
            document.Save("output.svg");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
