// Task: Create a CSS rule for groups, then add inline styles on elements to override color, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string outputPath = "output.svg";

        using (SVGDocument document = new SVGDocument())
        {
            // Build the SVG structure with a CSS rule for groups and inline style overrides
            new SVGSVGElementBuilder()
                .Width(200)
                .Height(200)
                .AddStyle(style => style.AddRule("g", "fill: lightgrey; stroke: black; stroke-width: 2;"))
                .AddG(g => g
                    .Id("myGroup")
                    .AddRect(r => r
                        .X(10)
                        .Y(10)
                        .Width(80)
                        .Height(50)
                        .SetAttribute("style", "fill: red; stroke: blue"))
                    .AddCircle(c => c
                        .Cx(150)
                        .Cy(50)
                        .R(30)
                        .SetAttribute("style", "fill: green; stroke: orange")))
                .Build(document.RootElement);

            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
