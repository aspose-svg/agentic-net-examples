// Task: Create a group with AddG, apply translation, then modify an existing circle's radius via its
//       builder; attach the constructed elements and save a local SVG document.

using System;
using System.Linq;
using System.Drawing;

using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file that contains a circle.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <g> group, apply a translation, add a shape inside it, and attach the group to the root.
            new SVGSVGElementBuilder()
                .AddG(g => g
                    .Transform(t => t.Translate(50, 30))
                    .AddCircle(c => c
                        .Cx(150).Cy(120).R(40)
                        .Fill(Color.LightBlue)
                        .Stroke(Color.DarkBlue)
                        .StrokeWidth(2)))
                .Build(svgRoot); // the group (with its child) is appended to the root element

            // Locate the first <circle> element in the document.
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                              .OfType<SVGCircleElement>()
                                              .FirstOrDefault();

            if (circle != null)
            {
                // Modify the circle's radius using the builder.
                new SVGCircleElementBuilder()
                    .R(80)               // new radius value
                    .Build(circle);      // apply changes to the existing element
            }

            // Save the modified SVG.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
