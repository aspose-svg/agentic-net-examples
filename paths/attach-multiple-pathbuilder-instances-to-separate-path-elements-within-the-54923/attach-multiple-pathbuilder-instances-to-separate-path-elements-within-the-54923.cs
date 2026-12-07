// Task: Attach multiple PathBuilder instances to separate <path> elements within the same SVG document;
//       assign PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // ----- create path data strings with PathBuilder -----
        var pb1 = new PathBuilder();
        string d1 = pb1
            .M(10, 10)      // move to (10,10)
            .L(190, 10)     // line to (190,10)
            .L(190, 190)    // line to (190,190)
            .L(10, 190)     // line to (10,190)
            .Z()            // close path
            .Build();

        var pb2 = new PathBuilder();
        string d2 = pb2
            .M(50, 150)                     // move to (50,150)
            .C(70, 50, 130, 50, 150, 150)   // cubic Bézier curve
            .Z()                             // close path
            .Build();

        // ----- build SVG document and attach the paths -----
        using (var document = new SVGDocument())
        {
            // Create the <svg> root and add two <path> elements.
            // The path data strings are assigned via SetAttribute("d", …).
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .AddPath(p => p
                    .SetAttribute("d", d1)          // first path data
                    .Fill(Color.LightBlue)
                    .Stroke(Color.DarkBlue)
                    .StrokeWidth(2))
                .AddPath(p => p
                    .SetAttribute("d", d2)          // second path data
                    .Fill(Color.LightGreen)
                    .Stroke(Color.DarkGreen)
                    .StrokeWidth(2))
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file.
            document.Save("multiple-paths.svg");
        }

        Console.WriteLine("Saved multiple-paths.svg");
    }
}
