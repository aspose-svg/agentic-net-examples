// Task: Instantiate SVGGElementBuilder, add three circles with distinct IDs, and export the SVG file; use
//       element-builder Build(document), attach returned children to the SVG root, and save the document.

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
            // Build the root <svg> element (required for a valid SVG file)
            SVGSVGElement rootSvg = new SVGSVGElementBuilder()
                .Width(200).Height(200)               // canvas size
                .ViewBox(0, 0, 200, 200)              // viewBox for scaling
                .Build(document.FirstChild as SVGSVGElement);

            // Build a <g> (group) element using SVGGElementBuilder
            SVGGElement group = new SVGGElementBuilder()
                .Build(document);                     // create the <g> element

            // Create three circles with distinct IDs
            SVGCircleElement circle1 = new SVGCircleElementBuilder()
                .Cx(50).Cy(50).R(30)                  // position and radius
                .Id("circle1")           // distinct ID
                .Fill(Paint.None).Stroke(Color.Black)
                .Build(document);

            SVGCircleElement circle2 = new SVGCircleElementBuilder()
                .Cx(150).Cy(50).R(30)
                .Id("circle2")
                .Fill(Paint.None).Stroke(Color.Red)
                .Build(document);

            SVGCircleElement circle3 = new SVGCircleElementBuilder()
                .Cx(100).Cy(150).R(30)
                .Id("circle3")
                .Fill(Paint.None).Stroke(Color.Blue)
                .Build(document);

            // Append circles to the group
            group.AppendChild(circle1);
            group.AppendChild(circle2);
            group.AppendChild(circle3);

            // Append the group to the root <svg> element
            document.RootElement.AppendChild(group);

            // Save the SVG document
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
