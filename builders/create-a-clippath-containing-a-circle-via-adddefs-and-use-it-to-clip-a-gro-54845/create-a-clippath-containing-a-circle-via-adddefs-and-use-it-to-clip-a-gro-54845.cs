// Task: Create a clipPath containing a circle via AddDefs and use it to clip a group; attach the constructed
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
            // Build the SVG structure
            new SVGSVGElementBuilder()
                .Width(200).Height(200) // canvas size
                // Define a clipPath that contains a circle
                .AddDefs(df => df
                    .AddClipPath(cp => cp
                        .Id("myClip")
                        .ClipPathUnits(CoordinateUnits.ObjectBoundingBox)
                        .AddCircle(c => c
                            .Cx(0.5f)          // center X (relative)
                            .Cy(0.5f)          // center Y (relative)
                            .R(0.4f)           // radius (relative)
                            .Fill(p => p.None()))))
                // Create a group that uses the clipPath
                .AddG(g => g
                    .Id("clippedGroup")
                    .ClipPath(p => p.ClipSourceId("myClip"))
                    .AddRect(r => r
                        .Rect(0, 0, 200, 200) // rectangle covering the canvas
                        .Fill(Color.Green)))
                // Build into the document's root <svg> element
                .Build(document.RootElement);

            // Save the SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
