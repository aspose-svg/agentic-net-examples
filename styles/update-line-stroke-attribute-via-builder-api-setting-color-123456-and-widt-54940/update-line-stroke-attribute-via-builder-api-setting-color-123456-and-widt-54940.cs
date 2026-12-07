// Task: Update line stroke attribute via Builder API, setting color #123456 and width 2, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element and add a <line> with the required stroke attributes
            new SVGSVGElementBuilder()
                .Width(200).Height(200) // optional canvas size
                .AddLine(line => line
                    .SetAttribute("x1", "10")
                    .SetAttribute("y1", "10")
                    .SetAttribute("x2", "190")
                    .SetAttribute("y2", "190")
                    .SetAttribute("stroke", "#123456")
                    .SetAttribute("stroke-width", "2"))
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
