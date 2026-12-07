// Task: Apply a lambda to set custom attributes on a <circle> before appending to root and saving; attach
//       the constructed elements and save a local SVG document.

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
            // Build a <circle> with custom attributes using a lambda
            new SVGSVGElementBuilder()
                .AddCircle(circle => circle
                    .Cx(120).Cy(80).R(40)                     // geometry
                    .Fill(Paint.None)                         // no fill
                    .Stroke(Color.DarkBlue)                   // stroke color
                    .StrokeWidth(3)                           // stroke width
                    .SetAttribute("data-custom", "example")) // custom attribute
                .Build(document.RootElement); // attach to the root <svg> element

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
