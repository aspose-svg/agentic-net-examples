// Task: Create reusable "waves" pattern, reference it in multiple shapes' fills, and output the SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string outputFile = "waves.svg";

        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElementBuilder svgBuilder = new SVGSVGElementBuilder()
                .Width(400).Height(200)
                .ViewBox(0, 0, 400, 200)
                .AddDefs(defs => defs
                    .AddPattern(p => p
                        .Id("waves")
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .Width(40).Height(20)
                        .AddPath(path => path
                            .D(d => d
                                .M(0, 10)
                                .C(10, 0, 30, 20, 40, 10)
                                .Z())
                            .Fill(Color.LightBlue))))
                .AddRect(rect => rect
                    .Rect(20, 20, 150, 100)
                    .Fill(paint => paint.PaintServerId("waves")))
                .AddCircle(circle => circle
                    .Cx(300).Cy(80).R(50)
                    .Fill(paint => paint.PaintServerId("waves")))
                .AddEllipse(ellipse => ellipse
                    .Cx(200).Cy(150).Rx(80).Ry(40)
                    .Fill(paint => paint.PaintServerId("waves")));

            svgBuilder.Build(document.FirstChild as SVGSVGElement);
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
