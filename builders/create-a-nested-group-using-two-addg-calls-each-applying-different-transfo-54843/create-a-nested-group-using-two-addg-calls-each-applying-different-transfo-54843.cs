// Task: Create a nested group using two AddG calls, each applying different transformations, then save.

// Program.cs
// Creates a new SVG document with a nested <g> structure using two AddG calls,
 // each applying a different transformation, and saves the result.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a fresh SVG document.
        using var document = new SVGDocument();

        // Build the SVG root element with nested groups.
        new SVGSVGElementBuilder()
            .AddG(outer => outer
                .Id("outerGroup")
                .Transform(t => t.Translate(50, 50))          // outer transformation
                .AddG(inner => inner
                    .Id("innerGroup")
                    .Transform(t => t.Scale(2))               // inner transformation
                    .AddRect(r => r
                        .Rect(10, 10, 80, 40)                // rectangle geometry
                        .Fill(Color.Red))))                   // rectangle fill
            .Build(document.RootElement);                       // create the SVG structure

        // Save the SVG file.
        const string outputPath = "output.svg";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
