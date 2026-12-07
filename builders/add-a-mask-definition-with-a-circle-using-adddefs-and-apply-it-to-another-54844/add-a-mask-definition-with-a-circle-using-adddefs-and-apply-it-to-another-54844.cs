// Task: Add a mask definition with a circle using AddDefs and apply it to another circle; attach the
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
        using (var document = new SVGDocument())
        {
            // Root <svg> element of the document
            var svgRoot = document.RootElement;

            // Build the SVG: define a mask containing a circle and apply it to another circle
            new SVGSVGElementBuilder()
                .AddDefs(df => df
                    .AddMask(m => m
                        .Id("myMask")
                        .MaskUnits(CoordinateUnits.ObjectBoundingBox)
                        .MaskContentUnits(CoordinateUnits.ObjectBoundingBox)
                        // Circle inside the mask (white area will be visible)
                        .AddCircle(c => c
                            .Cx(0.5).Cy(0.5).R(0.4)
                            .Fill(Color.White))))
                // Circle that uses the mask defined above
                .AddCircle(c => c
                    .Cx(100).Cy(100).R(80)
                    .Fill(Color.Blue)
                    .Mask(p => p.MaskSourceId("myMask")))
                .Build(svgRoot);

            // Save the SVG document
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
