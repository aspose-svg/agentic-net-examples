// Task: Generate an SVG with a programmatically defined fill and save the SVG for later use.

// Program.cs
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
            // Build the root <svg> element with a rectangle inside it
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200, LengthType.Px)          // canvas width
                .Height(200, LengthType.Px)         // canvas height
                .ViewBox(0, 0, 200, 200)           // viewBox
                .AddRect(r => r.Rect(20, 20, 160, 160)) // rectangle (no fill yet)
                .Build(document.FirstChild as SVGSVGElement);

            // Set a solid fill colour for the rectangle
            var rect = svg.QuerySelector("rect");
            rect?.SetAttribute("fill", Color.CornflowerBlue.Name);

            // Save the generated SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
