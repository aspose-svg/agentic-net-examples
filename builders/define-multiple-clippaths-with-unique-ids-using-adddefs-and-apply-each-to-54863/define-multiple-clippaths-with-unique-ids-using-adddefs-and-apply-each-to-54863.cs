// Task: Define multiple clipPaths with unique IDs using AddDefs and apply each to separate circles; attach
//       the constructed elements and save a local SVG document.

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
            // Build the <svg> element, define two clipPaths and two circles that use them
            new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                // Define clipPath definitions
                .AddDefs(defs => defs
                    .AddClipPath(cp => cp
                        .Id("clip1")
                        .ClipPathUnits(CoordinateUnits.ObjectBoundingBox)
                        // Shape that defines the clipping region for the first circle
                        .AddCircle(c => c
                            .Cx(.3).Cy(.5).R(.2)
                            .Fill(p => p.None())
                            .StrokeWidth(.15)
                            .Stroke(Color.Red)))
                    .AddClipPath(cp => cp
                        .Id("clip2")
                        .ClipPathUnits(CoordinateUnits.ObjectBoundingBox)
                        // Shape that defines the clipping region for the second circle
                        .AddCircle(c => c
                            .Cx(.7).Cy(.5).R(.2)
                            .Fill(p => p.None())
                            .StrokeWidth(.15)
                            .Stroke(Color.Blue))))
                // First circle uses the first clipPath
                .AddCircle(c => c
                    .Cx(50).Cy(100).R(40)
                    .Fill(Color.Green)
                    .ClipPath(p => p.ClipSourceId("clip1")))
                // Second circle uses the second clipPath
                .AddCircle(c => c
                    .Cx(150).Cy(100).R(40)
                    .Fill(Color.Orange)
                    .ClipPath(p => p.ClipSourceId("clip2")))
                // Build into the document's root element
                .Build(document.RootElement);

            // Save the SVG file
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
