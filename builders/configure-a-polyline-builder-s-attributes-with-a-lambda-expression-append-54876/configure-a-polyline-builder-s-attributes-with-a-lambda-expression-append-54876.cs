// Task: Configure a <polyline> builder's attributes with a lambda expression, append to root, and save the
//       SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Output file name
        const string outputFile = "output.svg";

        // Create an empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element and add a <polyline> configured via a lambda
            new SVGSVGElementBuilder()
                .Width(400).Height(300) // optional canvas size
                .AddPolyline(poly => poly
                    .Points(new double[] { 50, 50, 150, 50, 150, 150 }) // three points
                    .Stroke(Color.Blue)          // stroke colour
                    .Fill(Paint.None)            // no fill
                    .StrokeWidth(2))             // stroke thickness
                .Build(document.RootElement); // creates the <svg> root and inserts the polyline

            // Save the SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
