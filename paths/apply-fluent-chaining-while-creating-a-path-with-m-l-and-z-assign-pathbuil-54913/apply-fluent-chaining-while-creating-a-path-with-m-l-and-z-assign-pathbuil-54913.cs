// Task: Apply fluent chaining while creating a path with M, L, and Z; assign PathBuilder.Build() to a path d
//       attribute, attach the path to the SVG root, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Build the path data using PathBuilder with fluent M, L, Z commands
        var pathBuilder = new PathBuilder()
            .M(20, 20)   // Move to (20,20)
            .L(180, 20)  // Line to (180,20)
            .L(100, 150) // Line to (100,150)
            .Z();         // Close path
        string d = pathBuilder.Build(); // Get the SVG path string

        // Create a new SVG document and build the root <svg> element
        using (var document = new SVGDocument())
        {
            // Add a <path> element, assign the generated 'd' attribute, and set a fill color
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .SetAttribute("d", d)   // Assign path data
                    .Fill(Color.Teal))      // Fill color
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
