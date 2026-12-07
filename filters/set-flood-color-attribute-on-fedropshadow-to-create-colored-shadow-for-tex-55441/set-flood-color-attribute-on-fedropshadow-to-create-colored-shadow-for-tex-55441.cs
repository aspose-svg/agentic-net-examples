// Task: Set flood-color attribute on feDropShadow to create colored shadow for text element; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string outputFile = "colored-drop-shadow.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> element:
            // - <defs> with a filter containing a colored feDropShadow
            // - a visible <rect> that references the filter
            // - a <text> element that also references the same filter
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .AddDefs(d => d
                    .AddFilter(f => f
                        .Id("shadow")
                        .Width(150).Height(150)
                        .AddFeDropShadow(sh => sh
                            .Dx(3).Dy(3)
                            .StdDeviation(3)
                            .FloodColor(Color.LightCoral)   // set flood-color attribute
                        )
                    )
                )
                .AddRect(r => r
                    .Rect(20, 20, 200, 100)
                    .SetAttribute("fill", "orange")
                    .Filter(fl => fl.FilterId("shadow"))
                )
                .AddText(t => t
                    .X(30).Y(80)
                    .Fill(Color.CornflowerBlue)
                    .FontSize(48, LengthType.Pt)
                    .Filter(fl => fl.FilterId("shadow"))
                    .AddContent("Drop Shadow Effect")
                )
                .Build(document.RootElement);

            // Save the SVG file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
