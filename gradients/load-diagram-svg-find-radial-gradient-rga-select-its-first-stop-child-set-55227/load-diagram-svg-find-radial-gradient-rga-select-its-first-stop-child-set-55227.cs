// Task: Load diagram.svg, find radial gradient rgA, select its first stop child, set stop-color to #00AAFF,
//       and save updated.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "diagram.svg";
        const string outputFile = "updated.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <radialGradient id=""rgA"">
      <stop offset=""0%"" stop-color=""red"" />
      <stop offset=""100%"" stop-color=""blue"" />
    </radialGradient>
  </defs>
  <rect width=""200"" height=""200"" fill=""url(#rgA)"" />
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the radial gradient with id="rgA".
            Element gradient = document.QuerySelector("radialGradient#rgA");
            if (gradient == null)
                throw new InvalidOperationException("Radial gradient 'rgA' was not found.");

            // Get the first <stop> child and change its stop-color.
            Element firstStop = gradient.QuerySelector("stop");
            if (firstStop == null)
                throw new InvalidOperationException("No <stop> element found inside gradient 'rgA'.");

            firstStop.SetAttribute("stop-color", "#00AAFF");

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
