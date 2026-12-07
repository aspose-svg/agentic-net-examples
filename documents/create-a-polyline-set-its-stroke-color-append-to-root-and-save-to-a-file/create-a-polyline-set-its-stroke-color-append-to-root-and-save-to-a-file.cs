// Task: Create a polyline, set its stroke color, append to root, and save to a file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;
using Color = System.Drawing.Color;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build a polyline with three points and a blue stroke
            SVGPolylineElement polyline = new SVGPolylineElementBuilder()
                .Points(new double[] { 50, 50, 150, 80, 250, 50 })
                .Stroke(Color.FromArgb(0, 0, 255))
                .StrokeWidth(2)
                .Build(document);

            // Append the polyline to the root <svg> element
            document.RootElement.AppendChild(polyline);

            // Save the SVG to a file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
