// Task: Create a <polyline> element with a builder, define its attributes, and append it to the root <svg>;
//       attach the constructed elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element (required before adding children)
            var root = new SVGSVGElementBuilder()
                .Width(200)          // canvas width
                .Height(200)         // canvas height
                .Build(document.FirstChild as SVGSVGElement);

            // Build a <polyline> element with desired attributes
            var polyline = new SVGPolylineElementBuilder()
                .Points(new double[] { 20, 30, 80, 90, 150, 60 }) // vertex coordinates
                .Stroke(Color.FromArgb(80, 132, 132))            // stroke colour
                .Fill(Paint.None)                               // no fill
                .StrokeWidth(4)                                 // stroke thickness
                .Build(document);                               // create the element in the document

            // Append the polyline to the root <svg> element
            document.RootElement.AppendChild(polyline);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
