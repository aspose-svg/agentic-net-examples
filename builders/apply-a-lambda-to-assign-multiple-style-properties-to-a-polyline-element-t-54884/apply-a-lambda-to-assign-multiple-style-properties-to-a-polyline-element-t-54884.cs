// Task: Apply a lambda to assign multiple style properties to a <polyline> element, then append and save.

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
            // Build a <polyline> element with multiple style properties using a lambda
            new SVGSVGElementBuilder()
                .AddPolyline(p => p
                    .Points(new double[] { 50, 50, 150, 50, 150, 150 })
                    .Stroke(Color.Blue)          // stroke color
                    .Fill(Color.Yellow)          // fill color
                    .StrokeWidth(5))             // stroke width
                .Build(document.RootElement);    // attach to the document root

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
