// Task: Use the builder API to create nested groups with transformed rectangles and save the SVG to a file.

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
            // Build the <svg> root element with size and nested transformed groups
            new SVGSVGElementBuilder()
                .WithXlink()
                .Width(200).Height(200)
                // Outer group with translation and rotation
                .AddG(g => g
                    .Id("outer")
                    .Transform(t => t
                        .Translate(50, 50)
                        .Rotate(30))
                    // Inner group with scaling
                    .AddG(ig => ig
                        .Id("inner")
                        .Transform(t => t
                            .Scale(0.5f, 0.5f))
                        // Rectangle inside the inner group
                        .AddRect(r => r
                            .Rect(0, 0, 120, 80)
                            .Fill(Color.FromArgb(0, 128, 255)))))
                // Build the SVG element into the document
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputFile = "nested_groups.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
