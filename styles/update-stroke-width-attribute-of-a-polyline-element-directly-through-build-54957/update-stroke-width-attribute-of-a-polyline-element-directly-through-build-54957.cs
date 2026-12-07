// Task: Update stroke-width attribute of a polyline element directly through Builder API to increase line
//       thickness uniformly, then save.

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
            // Build a <polyline> element with points, stroke color and increased stroke width
            SVGPolylineElement polyline = new SVGPolylineElementBuilder()
                .Points(new double[] { 20, 20, 180, 20, 180, 120 }) // three points
                .Stroke(Color.Black)                               // line color
                .Fill(Paint.None)                                  // no fill
                .StrokeWidth(8)                                    // increased thickness
                .Build(document);                                  // create the element in the document

            // Append the polyline to the root <svg> element
            document.RootElement.AppendChild(polyline);

            // Save the resulting SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
