// Task: Define a mask with ID "circleMask" using AddDefs and reference it from a circle; attach the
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
            // Build the <svg> element, define a mask in <defs> and a circle that uses the mask
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // canvas size
                .AddDefs(defs => defs
                    // Define a mask with ID "circleMask"
                    .AddMask(mask => mask
                        .Id("circleMask")
                        .MaskUnits(CoordinateUnits.UserSpaceOnUse)
                        .MaskContentUnits(CoordinateUnits.UserSpaceOnUse)
                        // Content of the mask – a smaller white circle defines the visible area
                        .AddCircle(c => c
                            .Cx(100).Cy(100).R(40)
                            .Fill(Color.White))))
                // Add a blue circle that references the mask
                .AddCircle(circle => circle
                    .Cx(100).Cy(100).R(80)
                    .Fill(Color.Blue)
                    .Mask(p => p.MaskSourceId("circleMask")))
                // Build the constructed SVG into the document's root element
                .Build(document.RootElement);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
