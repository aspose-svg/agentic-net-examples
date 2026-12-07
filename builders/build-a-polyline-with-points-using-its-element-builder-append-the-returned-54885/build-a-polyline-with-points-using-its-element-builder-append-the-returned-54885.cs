// Task: Build a polyline with points using its element builder, append the returned element to an SVG root,
//       and save the SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create an empty SVG document with a default <svg> root element
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <polyline> element with a set of points
            SVGPolylineElement polyline = new SVGPolylineElementBuilder()
                .Points(new double[] { 50, 50, 150, 80, 250, 50 }) // three vertices
                .Stroke(Color.Blue)          // blue stroke
                .Fill(Paint.None)            // no fill
                .StrokeWidth(2)              // stroke width
                .Build(document);            // create the element in the document

            // Append the polyline to the root <svg> element
            document.RootElement.AppendChild(polyline);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
