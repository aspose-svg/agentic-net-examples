// Task: Load SVG, apply an HSLA transparent stroke to a circle element, then save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the SVG file that contains a circle (e.g., input.svg)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the first <circle> element in the document
            SVGCircleElement circle = document.RootElement.QuerySelector("circle") as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("No <circle> element found in the SVG.");

            // Apply a transparent HSLA stroke to the circle using an inline style
            // This overrides any stylesheet rules that might set the stroke.
            circle.Style.SetProperty("stroke", "hsla(209, 100%, 45%, 0.65)", string.Empty);

            // Save the modified SVG to a new file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
