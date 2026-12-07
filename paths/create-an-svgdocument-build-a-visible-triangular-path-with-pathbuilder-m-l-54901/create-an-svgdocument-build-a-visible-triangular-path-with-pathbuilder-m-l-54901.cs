// Task: Create an SVGDocument, build a visible triangular path with PathBuilder.M, L and Z, attach it to the
//       root, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG
//       root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // First SVG – build the triangle directly with the fluent D() lambda.
        using (SVGDocument doc1 = new SVGDocument())
        {
            // Create <svg> element and add a <path> that draws a triangle.
            SVGSVGElement svg1 = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(d => d
                        .M(50, 150)   // move to first vertex
                        .L(150, 150)  // line to second vertex
                        .L(100, 50)   // line to third vertex
                        .Z())          // close the path
                    .Fill(Color.Teal))   // give the triangle a fill colour
                .Build(doc1.FirstChild as SVGSVGElement);

            doc1.Save("triangle_builder.svg");
            Console.WriteLine("Saved triangle_builder.svg");
        }

        // Second SVG – build the path data string first, then assign it to the d attribute.
        using (SVGDocument doc2 = new SVGDocument())
        {
            // Build the path data string using PathBuilder.
            PathBuilder builder = new PathBuilder()
                .M(50, 150)
                .L(150, 150)
                .L(100, 50)
                .Z();
            string pathData = builder.Build();

            // Create <svg> element and add a <path> using the generated string.
            SVGSVGElement svg2 = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .D(d => d.AddPathSegment(pathData)) // set the d attribute from the string
                    .Fill(Color.Teal))
                .Build(doc2.FirstChild as SVGSVGElement);

            doc2.Save("triangle_string.svg");
            Console.WriteLine("Saved triangle_string.svg");
        }
    }
}
