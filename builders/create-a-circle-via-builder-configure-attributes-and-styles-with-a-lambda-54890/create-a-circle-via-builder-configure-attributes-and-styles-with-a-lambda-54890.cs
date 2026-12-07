// Task: Create a <circle> via builder, configure attributes and styles with a lambda, then build and save.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and add a <circle> using the fluent builder API.
            new SVGSVGElementBuilder()
                .AddCircle(circle => circle
                    .Cx(100).Cy(100).R(50)          // position and radius
                    .Fill(Color.Red)                // fill color
                    .Stroke(Paint.None)             // no stroke
                    .StrokeWidth(2))                // stroke width (ignored because stroke is none)
                .Build(document.RootElement);                  // attach the built <svg> element to the document

            // Save the SVG to a file in the working directory.
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
