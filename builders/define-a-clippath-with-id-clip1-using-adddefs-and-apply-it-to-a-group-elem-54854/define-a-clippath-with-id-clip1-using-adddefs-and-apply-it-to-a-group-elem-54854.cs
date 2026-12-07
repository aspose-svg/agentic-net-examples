// Task: Define a clipPath with ID "clip1" using AddDefs and apply it to a group element; attach the
//       constructed elements and save a local SVG document.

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
            // Build the root <svg> element, define a clipPath and a group that uses it
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // canvas size
                .AddDefs(def => def
                    // Define a clipPath with ID "clip1"
                    .AddClipPath(cp => cp
                        .Id("clip1")
                        // Simple rectangle inside the clipPath to define the clipping region
                        .AddRect(r => r
                            .Rect(20, 20, 160, 160)
                            .Fill(Paint.None))))
                // Create a group that references the clipPath
                .AddG(g => g
                    .Id("group1")
                    .ClipPath(p => p.ClipSourceId("clip1"))
                    // A rectangle that will be clipped
                    .AddRect(r => r
                        .Rect(0, 0, 200, 200)
                        .Fill(Color.Red)))
                // Build the <svg> element into the document
                .Build(document.RootElement);

            // Save the resulting SVG file
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
