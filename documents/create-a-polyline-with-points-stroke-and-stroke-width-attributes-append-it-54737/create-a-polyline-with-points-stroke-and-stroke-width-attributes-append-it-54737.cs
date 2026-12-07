// Task: Create a polyline with points, stroke and stroke-width attributes, append it to an SVG document, and
//       save a local SVG file.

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
            // Build a <polyline> element with points, stroke color and stroke width
            SVGPolylineElement polyline = new SVGPolylineElementBuilder()
                .Points(new double[] { 20, 20, 180, 20, 180, 180, 20, 180 }) // four vertices
                .Stroke(Color.Blue)          // stroke color
                .StrokeWidth(4)              // stroke width
                .Build(document);            // construct the element for the document

            // Append the polyline to the root <svg> element
            document.RootElement.AppendChild(polyline);

            // Save the SVG to a local file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
