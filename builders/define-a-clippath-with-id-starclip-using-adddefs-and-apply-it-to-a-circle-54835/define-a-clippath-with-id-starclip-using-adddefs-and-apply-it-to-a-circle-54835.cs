// Task: Define a clipPath with ID "starClip" using AddDefs and apply it to a circle; attach the constructed
//       elements and save a local SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> root element, define a clipPath and a circle that uses it
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // Canvas size
                .AddDefs(defs => defs
                    // Define a clipPath with ID "starClip"
                    .AddClipPath(cp => cp
                        .Id("starClip")
                        // Simple shape inside the clipPath (a circle defining the clipping area)
                        .AddCircle(c => c
                            .Cx(100).Cy(100).R(80)
                            .Fill(p => p.None()))))
                // Add a visible circle that will be clipped by "starClip"
                .AddCircle(c => c
                    .Cx(100).Cy(100).R(90)
                    .Fill(Color.CornflowerBlue)
                    .ClipPath(p => p.ClipSourceId("starClip")))
                // Build the constructed elements into the document's root <svg>
                .Build(document.RootElement);

            // Save the SVG file
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
