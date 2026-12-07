// Task: Define a filter with ID "shadow" using AddDefs and apply it to a circle; attach the constructed
//       elements and save a local SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            var svgRoot = document.RootElement;

            // Build a <defs> section that contains a filter with id "shadow"
            new SVGSVGElementBuilder()
                .AddDefs(defs => defs
                    .AddFilter(filter => filter
                        .Id("shadow")               // filter id
                        .X(0).Y(0)                  // filter region
                        .Width(200).Height(200)
                        // Add a simple drop‑shadow primitive
                        .AddFeDropShadow(ds => ds
                            .Dx(2)                  // horizontal offset
                            .Dy(2)                  // vertical offset
                            .StdDeviation(2)        // blur amount
                        )
                    )
                )
                .Build(svgRoot); // attach the <defs> to the document root

            // Create a circle and apply the filter defined above
            var circle = new SVGCircleElementBuilder()
                .Cx(100)                         // centre X
                .Cy(100)                         // centre Y
                .R(50)                           // radius
                .Fill(Color.CornflowerBlue)      // fill colour
                .Filter(flt => flt.FilterId("shadow"))          // reference the filter
                .Build(document);                // build the element

            // Append the circle to the root <svg>
            svgRoot.AppendChild(circle);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
