// Task: Create a group with AddG, apply a skewX transform through the builder's transform configuration, add
//       a circle, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element, add a transformed group with a circle, and attach it to the document.
            new SVGSVGElementBuilder()
                .Width(200).Height(200)               // Set canvas size.
                .AddG(g => g
                    .Transform(t => t.SkewX(30))      // Apply a skewX transform to the group.
                    .AddCircle(c => c
                        .Cx(100).Cy(100).R(50)       // Circle geometry.
                        .Fill(Color.CornflowerBlue))) // Fill color.
                .Build(document.RootElement);                     // Build into the document.

            // Save the resulting SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
