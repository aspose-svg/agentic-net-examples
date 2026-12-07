// Task: Define a filter with ID "glow" using AddDefs and apply it to a group element; attach the constructed
//       elements and save a local SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Build the SVG structure:
            // 1. Add a <defs> element that contains a <filter> with id "glow" and a Gaussian blur primitive.
            // 2. Add a <g> (group) element that references the filter and contains a rectangle.
            new SVGSVGElementBuilder()
                .AddDefs(defs => defs
                    .AddFilter(filter => filter
                        .Id("glow")
                        .AddFeGaussianBlur(blur => blur.StdDeviation(3))))
                .AddG(g => g
                    .Id("glowGroup")
                    .Filter(f => f.FilterId("glow"))
                    .AddRect(rect => rect
                        .Rect(20, 20, 120, 80)
                        .Fill(Color.LightBlue)))
                .Build(svgRoot);

            // Save the resulting SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
