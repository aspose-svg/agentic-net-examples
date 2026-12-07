// Task: Use the SVG Builder API to construct a rectangle with a solid fill and save as builder_rect.svg.

// Program.cs
using System;
using System.Drawing;               // For Color
using Aspose.Svg;                    // SVGDocument, SVGSVGElement, etc.
using Aspose.Svg.Builder;            // Builder classes and LengthType

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and a rectangle inside it
            var svg = new SVGSVGElementBuilder()
                // Set canvas size (optional)
                .Width(200, LengthType.Px)
                .Height(150, LengthType.Px)
                // Add a rectangle with solid fill
                .AddRect(r => r
                    .Rect(20, 20, 160, 110)               // x, y, width, height
                    .Fill(Color.SteelBlue))                // solid fill colour
                // Build the SVG element into the document's root
                .Build(document.RootElement as SVGSVGElement);

            // Save the resulting SVG file
            const string outputFile = "builder_rect.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
