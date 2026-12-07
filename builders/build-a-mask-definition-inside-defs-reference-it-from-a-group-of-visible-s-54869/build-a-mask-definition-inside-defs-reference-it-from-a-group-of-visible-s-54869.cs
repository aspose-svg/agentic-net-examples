// Task: Build a mask definition inside defs, reference it from a group of visible shapes, and save SVG.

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
            // Build the SVG structure:
            // - a mask definition inside <defs> with varying opacity
            // - a group of visible shapes that references the mask
            var svgBuilder = new SVGSVGElementBuilder()
                // Define the mask in <defs>
                .AddDefs(df => df
                    .AddMask(m => m
                        .Id("myMask")
                        .MaskUnits(CoordinateUnits.ObjectBoundingBox)
                        .MaskContentUnits(CoordinateUnits.ObjectBoundingBox)
                        // Left half opaque (white), right half transparent (black)
                        .AddRect(r => r
                            .Rect(0, 0, 0.5, 1)   // objectBoundingBox coordinates
                            .Fill(Color.White))
                        .AddRect(r => r
                            .Rect(0.5, 0, 0.5, 1)
                            .Fill(Color.Black))))
                // Define a group that uses the mask
                .AddG(g => g
                    .Id("maskedGroup")
                    .Mask(p => p.MaskSourceId("myMask"))
                    // Visible shapes inside the group
                    .AddRect(r => r
                        .Rect(50, 50, 200, 150)
                        .Fill(Color.Red))
                    .AddCircle(c => c
                        .Cx(150).Cy(125).R(50)
                        .Fill(Color.Blue)));

            // Build the SVG tree into the document's root <svg> element
            svgBuilder.Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
