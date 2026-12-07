// Task: Construct a nonempty SVG path with PathBuilder, add it with SVGSVGElementBuilder, build the
//       document, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path to the SVG
//       root, and save SVG.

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
            // Build a non‑empty path data string using PathBuilder
            var pathBuilder = new PathBuilder();
            pathBuilder
                .M(10, 10)   // Move to (10,10)
                .L(190, 10)  // Line to (190,10)
                .L(190, 190) // Line to (190,190)
                .L(10, 190)  // Line to (10,190)
                .Z();         // Close path
            string d = pathBuilder.Build(); // Path data string

            // Create the <svg> root element with a <path> child.
            // The path's "d" attribute is set to the string produced above.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .AddPath(p => p
                    .SetAttribute("d", d)   // Assign the built path data
                    .Fill(Color.CornflowerBlue)) // Example fill colour
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
