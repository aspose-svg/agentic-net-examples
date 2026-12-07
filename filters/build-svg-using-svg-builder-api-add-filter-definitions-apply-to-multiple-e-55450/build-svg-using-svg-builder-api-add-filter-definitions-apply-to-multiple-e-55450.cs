// Task: Build SVG using SVG Builder API, add filter definitions, apply to multiple elements, and save;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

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
            // Build the root <svg> element, define a filter in <defs>,
            // and add shapes that reference the filter.
            new SVGSVGElementBuilder()
                .WithXlink()                     // Enable xlink attributes
                .Width(400).Height(300)          // Canvas size
                .AddDefs(d => d
                    // Define a filter with ID 'spotlight'
                    .AddFilter(f => f.Id("spotlight")
                        // Use an external image as a filter primitive
                        .AddFeImage(i => i
                            .ColorInterpolationFilters(ColorInterpolation.SRGB)
                            .Href("image.png")          // Local image file
                            .Result("img"))
                        // Add a flood fill primitive
                        .AddFeFlood(fl => fl
                            .ColorInterpolationFilters(ColorInterpolation.SRGB)
                            .Result("floodFill")
                            .X(0).Y(0)
                            .Width(100, LengthType.Percentage)
                            .Height(100, LengthType.Percentage)
                            .FloodColor(Color.FromArgb(0, 210, 2))
                            .FloodOpacity(1))
                        // Blend the image and flood fill
                        .AddFeBlend(bl => bl
                            .In("img")
                            .In2("floodFill")
                            .Mode(BlendMode.Color))))
                // Rectangle that uses the filter
                .AddRect(r => r
                    .Rect(20, 20, 150, 100)
                    .Fill(Color.LightBlue)
                    .Filter(fl => fl.FilterId("spotlight")))
                // Circle that also uses the same filter
                .AddCircle(c => c
                    .Cx(300).Cy(150).R(50)
                    .Fill(Color.Orange)
                    .Filter(fl => fl.FilterId("spotlight")))
                // Build the SVG element into the document
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
