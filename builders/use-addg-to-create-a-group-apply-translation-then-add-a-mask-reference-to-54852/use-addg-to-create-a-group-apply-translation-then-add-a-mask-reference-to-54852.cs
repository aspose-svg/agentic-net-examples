// Task: Use AddG to create a group, apply translation, then add a mask reference to a circle; attach the
//       constructed elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string outputFile = "output.svg";

        // Create a new SVG document.
        using (var document = new SVGDocument())
        {
            var svgRoot = document.RootElement;

            // Build the SVG content:
            // 1. Define a mask with varying opacity.
            // 2. Create a group with a translation.
            // 3. Add a circle inside the group that references the mask.
            new SVGSVGElementBuilder()
                .AddDefs(d => d
                    .AddMask(m => m
                        .Id("myMask")
                        // Varying mask content: a white circle and a black rectangle.
                        .AddCircle(c => c
                            .Cx(30).Cy(30).R(20)
                            .Fill(Color.White))
                        .AddRect(r => r
                            .Rect(60, 0, 40, 100)
                            .Fill(Color.Black))))
                .AddG(g => g
                    .Transform(t => t.Translate(20, 20))
                    .AddCircle(c => c
                        .Cx(50).Cy(50).R(30)
                        .Fill(Color.Blue)
                        .Mask(m => m.MaskSourceId("myMask"))))
                .Build(svgRoot);

            // Save the SVG file.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
