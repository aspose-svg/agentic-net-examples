// Task: Load an SVG, create a text element with a pattern fill, set SVGSaveOptions.VectorizeText to true for
//       SVGDocument.Save, and save the patterned SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Build a pattern definition and a text element that uses the pattern as fill
            var svgBuilder = new SVGSVGElementBuilder()
                // Define a reusable pattern with a simple background rect and a navy circle motif
                .AddPattern(p => p
                    .Id("MyPattern")
                    .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                    .Width(30).Height(30)
                    .AddRect(r => r
                        .Rect(0, 0, 30, 30)
                        .Fill(Color.LightGray))
                    .AddCircle(c => c
                        .Cx(15).Cy(15).R(5)
                        .Fill(Color.Navy)))
                // Add a text element that references the pattern for its fill
                .AddText(t => t
                    .X(50).Y(150)
                    .Fill(pt => pt.PaintServerId("MyPattern"))
                    .FontFamily("Arial")
                    .FontSize(40)
                    .AddContent("Patterned Text"));

            // Append the new pattern and text to the existing SVG root element
            svgBuilder.Build(document.RootElement);

            // Configure save options to vectorize text (glyphs become <path> elements)
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the modified SVG with vectorized text
            document.Save("output.svg", saveOptions);
        }

        Console.WriteLine("Saved output.svg");
    }
}
