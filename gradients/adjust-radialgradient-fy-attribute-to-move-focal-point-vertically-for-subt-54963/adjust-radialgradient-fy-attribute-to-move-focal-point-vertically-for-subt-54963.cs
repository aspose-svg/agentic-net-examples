// Task: Adjust radialGradient fy attribute to move focal point vertically for subtle shading, then save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file.
        using (var document = new SVGDocument("input.svg"))
        {
            // Locate the radial gradient with id="radialGradient1".
            var gradient = document.RootElement
                .QuerySelector("radialGradient#radialGradient1") as SVGRadialGradientElement;

            if (gradient == null)
                throw new InvalidOperationException("Radial gradient 'radialGradient1' not found.");

            // Adjust the vertical focal point (fy) to create subtle shading.
            // Here we set it to 0.6 (60% of the bounding box height).
            gradient.SetAttribute("fy", "0.6");

            // Save the modified SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
