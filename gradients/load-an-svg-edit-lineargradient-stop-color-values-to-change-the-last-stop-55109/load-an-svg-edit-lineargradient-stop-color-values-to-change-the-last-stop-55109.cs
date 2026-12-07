// Task: Load an SVG, edit linearGradient stop-color values to change the last stop to HSLA 120,100%,50%,0.8,
//       then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the linear gradient with id="linearGradient1".
            SVGLinearGradientElement gradient = document
                .QuerySelector("linearGradient#linearGradient1") as SVGLinearGradientElement;

            if (gradient == null)
                throw new InvalidOperationException("Linear gradient with id 'linearGradient1' not found.");

            // Locate all <stop> elements inside the gradient and keep the last one.
            SVGStopElement lastStop = null;
            foreach (Element node in gradient.QuerySelectorAll("stop"))
            {
                lastStop = node as SVGStopElement;
            }

            if (lastStop == null)
                throw new InvalidOperationException("No <stop> elements found in the gradient.");

            // Change the stop-color of the last stop to HSLA(120,100%,50%,0.8).
            lastStop.SetAttribute("stop-color", "hsla(120,100%,50%,0.8)");

            // Save the edited SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
