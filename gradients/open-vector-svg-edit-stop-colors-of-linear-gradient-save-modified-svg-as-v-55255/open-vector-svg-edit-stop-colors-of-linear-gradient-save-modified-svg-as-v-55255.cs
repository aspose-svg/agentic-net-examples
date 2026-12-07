// Task: Open vector.svg, edit stop colors of linear gradient, save modified SVG as vector_mod.svg.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string inputFile = "vector.svg";
        const string outputFile = "vector_mod.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <linearGradient id=""grad1"">
      <stop offset=""0%"" stop-color=""red"" />
      <stop offset=""100%"" stop-color=""blue"" />
    </linearGradient>
  </defs>
  <rect width=""200"" height=""200"" fill=""url(#grad1)"" />
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the first <linearGradient> element.
            var gradients = document.RootElement.QuerySelectorAll("linearGradient");
            if (gradients.Length == 0)
                throw new InvalidOperationException("No <linearGradient> element found in the SVG.");

            var linearGradient = (SVGLinearGradientElement)gradients[0];

            // Get its <stop> children.
            var stops = linearGradient.QuerySelectorAll("stop");
            if (stops.Length == 0)
                throw new InvalidOperationException("The linear gradient contains no <stop> elements.");

            // New colors to apply.
            string[] newColors = { "#ff0000", "#00ff00", "#0000ff" };

            // Update each stop's 'stop-color' attribute.
            for (int i = 0; i < stops.Length; i++)
            {
                var stop = (SVGStopElement)stops[i];
                string color = i < newColors.Length ? newColors[i] : newColors[newColors.Length - 1];
                stop.SetAttribute("stop-color", color);
            }

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
