// Task: Use the SVG Builder API to create a circle with a radial gradient fill and save as
//       builder_circle.svg.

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
            // Build the <svg> root element with a radial gradient definition and a circle that uses it
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // canvas size
                .AddDefs(def => def
                    // Define a radial gradient with two color stops
                    .AddRadialGradient(id: "grad1", cx: 0.5, cy: 0.5, r: 0.5, extend: g => g
                        .AddStop(offset: 0,   stopColor: Color.Yellow)
                        .AddStop(offset: 1,   stopColor: Color.Red)
                    )
                )
                // Add a circle centered at (100,100) with radius 80, filled by the gradient
                .AddCircle(r: 80,
                           fill: "url(#grad1)",
                           stroke: Color.Black,
                           extend: c => c.Cx(100).Cy(100).StrokeWidth(2))
                // Build the constructed SVG tree into the document's root element
                .Build(document.RootElement);

            // Save the resulting SVG file
            document.Save("builder_circle.svg");
        }

        Console.WriteLine("Saved builder_circle.svg");
    }
}
