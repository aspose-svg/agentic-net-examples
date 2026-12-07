// Task: Define a blur filter with id f11 in defs, apply it to a visible circle rather than a clipPath
//       definition, and save SVG.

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
            // Build the SVG root: add <defs> with a blur filter (id="f11")
            // and a visible circle that uses this filter.
            new SVGSVGElementBuilder()
                .AddDefs(d => d
                    .AddFilter(f => f
                        .Id("f11")                         // filter id
                        .AddFeGaussianBlur(g => g
                            .StdDeviation(5, 5)))          // blur amount
                )
                .AddCircle(c => c
                    .Cx(120).Cy(120).R(60)                // circle geometry
                    .Fill(Color.CornflowerBlue)           // fill colour
                    .Filter(fl => fl.FilterId("f11")))    // apply the blur filter
                .Build(document.RootElement);               // insert into the document

            // Save the resulting SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
