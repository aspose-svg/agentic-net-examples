// Task: Use AddDefs to define a mask with ID "maskA" containing a circle and reference it; attach the
//       constructed elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> root, define a mask with a circle, and apply the mask to a rectangle
            new SVGSVGElementBuilder()
                .Width(300)                     // canvas width
                .Height(200)                    // canvas height
                .AddDefs(df => df
                    // Define mask "maskA" containing a white circle
                    .AddMask(m => m
                        .Id("maskA")
                        .AddCircle(c => c
                            .Cx(150)          // center X
                            .Cy(100)          // center Y
                            .R(80)            // radius
                            .Fill(Color.White) // mask shape (white = visible)
                        )
                    )
                )
                // Rectangle that uses the mask
                .AddRect(r => r
                    .Rect(0, 0, 300, 200)          // position and size
                    .Fill(Color.Blue)              // rectangle fill
                    .Mask(p => p.MaskSourceId("maskA")) // reference the mask
                )
                .Build(document.RootElement); // attach to the document

            // Save the SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
