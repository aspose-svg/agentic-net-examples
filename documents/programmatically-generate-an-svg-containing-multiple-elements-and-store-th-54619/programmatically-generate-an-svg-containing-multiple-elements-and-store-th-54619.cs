// Task: Programmatically generate an SVG containing multiple elements and store the resulting SVG file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string outputPath = "output.svg";

        using (SVGDocument document = new SVGDocument())
        {
            // Set basic attributes on the root <svg> element
            document.RootElement.SetAttribute("width", "400");
            document.RootElement.SetAttribute("height", "300");
            document.RootElement.SetAttribute("xmlns", "http://www.w3.org/2000/svg");

            // ---------- Rectangle ----------
            var rect = new SVGRectElementBuilder()
                .Id("rect1")
                .X(50)
                .Y(40)
                .Width(120)
                .Height(80)
                .Fill(Color.LightBlue)
                .Stroke(Color.Black)
                .StrokeWidth(2)
                .Build(document);
            document.RootElement.AppendChild(rect);

            // ---------- Circle ----------
            var circle = new SVGCircleElementBuilder()
                .Id("circle1")
                .Cx(250)
                .Cy(150)
                .R(60)
                .Fill(Color.Orange)
                .Stroke(Color.Black)
                .StrokeWidth(2)
                .Build(document);
            document.RootElement.AppendChild(circle);

            // ---------- Line ----------
            var line = new SVGLineElementBuilder()
                .Id("line1")
                .X1(0)
                .Y1(0)
                .X2(400)
                .Y2(300)
                .Stroke(Color.Red)
                .StrokeWidth(1)
                .Build(document);
            document.RootElement.AppendChild(line);

            // ---------- Text ----------
            var text = new SVGTextElementBuilder()
                .Id("text1")
                .X(200)
                .Y(20)
                .Fill(Color.Black)
                .Build(document);
            text.TextContent = "Generated SVG";
            document.RootElement.AppendChild(text);

            // Save the generated SVG to a file
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
