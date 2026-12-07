// Task: Instantiate SVGGElementBuilder to build a <g> element, add a circle child, and save; use element-
//       builder Build(document), attach returned children to the SVG root, and save the document.

using System;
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

            // Build a <g> (group) element using SVGGElementBuilder
            SVGGElement group = new SVGGElementBuilder()
                .Build(document);

            // Build a <circle> element using SVGCircleElementBuilder
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(50)          // X‑coordinate of the centre
                .Cy(50)          // Y‑coordinate of the centre
                .R(40)           // Radius
                .Build(document);

            // Append the circle to the group
            group.AppendChild(circle);

            // Append the group to the SVG root
            svgRoot.AppendChild(group);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
