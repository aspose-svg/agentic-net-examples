// Task: Use the SVG Builder API to create a drop shadow filter and apply it to a circle, then save.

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
            // Build the <svg> root, a <defs> with a drop‑shadow filter, and a circle that uses the filter
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // canvas size
                .AddDefs(d => d
                    .AddFilter(f => f
                        .Id("shadow")                       // filter id
                        // feDropShadow primitive
                        .AddFeDropShadow(ds => ds
                            .In("SourceAlpha")
                            .Dx(5)
                            .Dy(5)
                            .StdDeviation(2)
                            .Result("shadow"))))
                .AddCircle(c => c
                    .Cx(100).Cy(100).R(40)                // circle geometry
                    .Fill(Color.CornflowerBlue)            // fill colour
                    .Filter(fl => fl.FilterId("shadow")))  // apply the filter
                .Build(document.RootElement);               // add everything to the document

            // Save the resulting SVG
            const string outputFile = "drop-shadow-circle.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
