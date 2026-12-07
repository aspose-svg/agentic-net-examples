// Task: Modify an existing <polyline> element's attributes using its builder and rebuild the SVG document;
//       attach the constructed elements and save a local SVG document.

using System;
using System.Linq;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file that contains a <polyline> element.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Locate the first <polyline> element in the document.
            SVGPolylineElement polyline = document.GetElementsByTagName("polyline")
                                                   .FirstOrDefault() as SVGPolylineElement;
            if (polyline == null)
                throw new InvalidOperationException("No <polyline> element found in the SVG.");

            // Modify the polyline's attributes using the builder.
            new SVGPolylineElementBuilder()
                .Stroke(Color.Red)                     // Change stroke color.
                .StrokeWidth(5)                        // Set a thicker stroke.
                .Fill(Paint.None)                      // Keep fill transparent.
                .Points(new double[] { 50, 50, 150, 50, 150, 150, 50, 150 }) // New points.
                .Build(polyline);                      // Apply changes to the existing element.

            // Save the updated SVG document.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
