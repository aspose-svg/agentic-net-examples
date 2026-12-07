// Task: Use AddRule to define a selector for polygons setting fill-opacity to 0.5 and stroke-dasharray to
//       5,5, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element, add a style rule for polygons,
            // and add a polygon so the file contains a matching element.
            new SVGSVGElementBuilder()
                .Width(200)
                .Height(200)
                .AddStyle(style => style
                    .Type("text/css")
                    .AddRule("polygon", "fill-opacity:0.5;stroke-dasharray:5,5;"))
                .AddPolygon(polygon => polygon
                    .Points(new double[] { 50, 150, 150, 150, 100, 50 })
                    .Fill(Color.Blue)
                    .Stroke(Color.Black)
                    .StrokeWidth(2))
                .Build(document.RootElement);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
