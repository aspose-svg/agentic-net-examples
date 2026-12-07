// Task: Use SVGPathElementBuilder to set the "d" attribute from a PathBuilder containing combined segments;
//       assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element (200x200 canvas)
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .Build(document.FirstChild as SVGSVGElement);

            // Build combined path data with PathBuilder
            PathBuilder pb = new PathBuilder()
                .M(50, 50).L(150, 50).L(100, 150).Z()          // first triangle
                .M(60, 60).L(140, 60).L(140, 140).L(60, 140).Z(); // second square

            // Create a <path> element using SVGPathElementBuilder and assign the built data
            SVGPathElementBuilder pathBuilder = new SVGPathElementBuilder()
                .D(d => d.AddPathSegment(pb.Build()))
                .Fill(Color.LightBlue)
                .Stroke(Color.DarkBlue)
                .StrokeWidth(2);

            // Build the path element and attach it to the SVG root
            SVGPathElement pathElement = pathBuilder.Build(document);
            svg.AppendChild(pathElement);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
