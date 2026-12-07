// Task: Read map.svg, change stop-color of first stop in radial gradient #rg1 to #FFAA00 using SetAttribute,
//       save map_stop1.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "map.svg";
        const string outputFile = "map_stop1.svg";

        // Ensure a source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <radialGradient id=""rg1"">
      <stop offset=""0%"" stop-color=""#000000"" />
      <stop offset=""100%"" stop-color=""#FFFFFF"" />
    </radialGradient>
  </defs>
  <rect width=""200"" height=""200"" fill=""url(#rg1)"" />
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the radial gradient with id="rg1"
            Element radialGradient = document.QuerySelector("#rg1");
            if (radialGradient == null)
                throw new InvalidOperationException("Radial gradient with id 'rg1' not found.");

            // Get the first <stop> element inside the gradient
            Element firstStop = radialGradient.QuerySelector("stop");
            if (firstStop == null)
                throw new InvalidOperationException("No <stop> element found inside gradient 'rg1'.");

            // Change its stop-color attribute using SetAttribute as required
            firstStop.SetAttribute("stop-color", "#FFAA00");

            // Save the modified SVG to a new file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
