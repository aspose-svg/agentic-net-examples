// Task: Create a <polyline> element, set custom attributes via lambda, and append it to the root; attach the
//       constructed elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and add a <polyline> with custom attributes.
            // The lambda configures the polyline using the fluent builder API.
            SVGSVGElement root = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddPolyline(poly => poly
                    .Points(new double[] { 50, 50, 150, 50, 150, 150, 50, 150 })
                    .Stroke(Color.Blue)
                    .Fill(Paint.None)
                    .StrokeWidth(2)
                    // Custom attribute added via the builder extension method.
                    .SetAttribute("data-info", "example"))
                .Build(document.RootElement); // attaches the built <svg> to the document

            // Save the resulting SVG file.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
