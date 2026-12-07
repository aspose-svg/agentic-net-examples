// Task: Chain multiple builder calls to create a <circle>, <polyline>, and text element within a single
//       fluent statement; attach the constructed elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (var document = new SVGDocument())
        {
            // Build <svg> with a circle, a polyline, and a text element in a single fluent chain
            new SVGSVGElementBuilder()
                .Width(400).Height(300)                     // set canvas size
                .AddCircle(c => c
                    .Cx(200).Cy(150).R(50)                 // position and radius
                    .Fill(Color.Red))                      // red fill
                .AddPolyline(p => p
                    .Points(new double[] { 100, 200, 150, 250, 200, 200 }) // polyline coordinates
                    .Stroke(Color.Blue)                    // stroke color
                    .Fill(Paint.None))                     // no fill
                .AddText("Hello Aspose", x: 50, y: 50, fontSize: 24, fill: Color.Green) // text element
                .Build(document.RootElement);               // attach to the document

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
