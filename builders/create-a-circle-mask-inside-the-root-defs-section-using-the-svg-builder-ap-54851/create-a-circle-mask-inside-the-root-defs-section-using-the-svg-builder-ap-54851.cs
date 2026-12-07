// Task: Create a circle mask inside the root defs section using the SVG Builder API, reference it from a
//       visible shape, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element, define a mask in <defs>,
            // and apply the mask to a visible rectangle
            new SVGSVGElementBuilder()
                // Optional size – you can adjust as needed
                .Width(200, LengthType.Px).Height(200, LengthType.Px)
                // Define the mask inside <defs>
                .AddDefs(df => df
                    .AddMask(m => m
                        .Id("circleMask")
                        .MaskUnits(CoordinateUnits.ObjectBoundingBox)
                        .MaskContentUnits(CoordinateUnits.ObjectBoundingBox)
                        // White area of the mask (visible)
                        .AddCircle(c => c
                            .Cx(0.5).Cy(0.5).R(0.4)
                            .Fill(Color.White))))
                // Add a rectangle that uses the mask
                .AddRect(r => r
                    .Rect(0, 0, 200, 200)
                    .Fill(Color.Blue)
                    .Mask(p => p.MaskSourceId("circleMask")))
                // Build into the document's root element
                .Build(document.RootElement);

            // Save the resulting SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
