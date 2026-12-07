// Task: Use AddDefs to create a filter with ID "blur" and apply it to a group element; attach the
//       constructed elements and save a local SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> root element, add a <defs> with a blur filter,
            // and a <g> element that uses the filter.
            new SVGSVGElementBuilder()
                .AddDefs(d => d
                    .AddFilter(f => f
                        .Id("blur")                                   // filter id
                        .AddFeGaussianBlur(g => g.StdDeviation(4, 4)) // blur primitive
                    )
                )
                .AddG(g => g
                    .Id("blurGroup")
                    .Filter(fl => fl.FilterId("blur"))               // apply the filter to the group
                    .AddCircle(c => c
                        .Cx(60).Cy(60).R(30)                         // simple circle inside the group
                        .Fill(Color.FromArgb(0, 255, 0))
                    )
                )
                .Build(document.RootElement); // attach built content to the document

            // Save the resulting SVG file.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
