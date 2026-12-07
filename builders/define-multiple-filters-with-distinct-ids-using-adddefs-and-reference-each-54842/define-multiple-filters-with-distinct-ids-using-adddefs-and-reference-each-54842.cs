// Task: Define multiple filters with distinct IDs using AddDefs and reference each from separate groups;
//       attach the constructed elements and save a local SVG document.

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
            // Build the SVG structure
            new SVGSVGElementBuilder()
                .WithXlink()
                .Width(400).Height(300)

                // Define two filters inside <defs>
                .AddDefs(d => d
                    .AddFilter(f => f
                        .Id("blur1")
                        .AddFeGaussianBlur(gb => gb
                            .In("SourceGraphic")
                            .StdDeviation(2, 2)))
                    .AddFilter(f => f
                        .Id("blur2")
                        .AddFeGaussianBlur(gb => gb
                            .In("SourceGraphic")
                            .StdDeviation(5, 5))))

                // First group uses the first filter
                .AddG(g => g
                    .Id("group1")
                    .Filter(fl => fl.FilterId("blur1"))
                    .AddRect(r => r
                        .Rect(10, 10, 100, 100)
                        .Fill(Color.LightBlue)))

                // Second group uses the second filter
                .AddG(g => g
                    .Id("group2")
                    .Filter(fl => fl.FilterId("blur2"))
                    .AddRect(r => r
                        .Rect(150, 10, 100, 100)
                        .Fill(Color.LightCoral)))

                // Build into the document's root <svg> element
                .Build(document.RootElement);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
