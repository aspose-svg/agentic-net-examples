// Task: Update attributes of an existing SVGCircleElement through its builder and save the changes.

using System;
using System.Linq;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file that contains at least one <circle> element.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Retrieve the first <circle> element in the document.
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                              .First() as SVGCircleElement;

            // Update the circle's visual attributes using the fluent builder.
            new SVGCircleElementBuilder()
                .Stroke(Color.DarkRed)   // Set stroke color.
                .Fill(Color.LightGray)   // Set fill color.
                .Build(circle);          // Apply the changes to the existing element.

            // Save the modified SVG to a new file.
            document.Save("output.svg");
        }

        // Inform the user about the generated file.
        Console.WriteLine("Saved output.svg");
    }
}
