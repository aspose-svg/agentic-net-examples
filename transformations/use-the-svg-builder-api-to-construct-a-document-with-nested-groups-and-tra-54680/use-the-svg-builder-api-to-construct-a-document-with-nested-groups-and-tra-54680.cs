// Task: Use the SVG Builder API to construct a document with nested groups and transform attributes, then
//       save.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element with width/height and nested groups.
            // Outer group is translated, inner group is scaled, and a rectangle is added inside.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddG(g => g
                    .Id("outerGroup")
                    .Transform(t => t.Translate(50, 50))          // translate outer group
                    .AddG(inner => inner
                        .Id("innerGroup")
                        .Transform(t => t.Scale(2))               // scale inner group
                        .AddRect(r => r
                            .Rect(0, 0, 120, 60)                // rectangle geometry
                            .Fill(Color.CornflowerBlue)          // fill color
                            .Stroke(Color.Black)                 // stroke color
                            .StrokeWidth(2))))                    // stroke width
                .Build(document.FirstChild as SVGSVGElement);

            // Save the constructed SVG to a file.
            const string outputFile = "nested-groups.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
