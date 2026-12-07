// Task: Attach the constructed PathBuilder to a <path> element using SVGPathElementBuilder; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Initialize a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Create the root <svg> element
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .Build(document.RootElement);

            // Build path data with PathBuilder
            PathBuilder pb = new PathBuilder();
            pb.M(20, 20)
              .L(180, 20)
              .L(180, 180)
              .Z();
            string d = pb.Build();

            // Create a <path> element, assign the built data via the fluent D method
            SVGPathElement path = new SVGPathElementBuilder()
                .D(p => p.AddPathSegment(d))
                .Fill(Color.Teal)
                .Build(document);

            // Attach the path to the SVG root
            svg.AppendChild(path);

            // Save the SVG document
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
