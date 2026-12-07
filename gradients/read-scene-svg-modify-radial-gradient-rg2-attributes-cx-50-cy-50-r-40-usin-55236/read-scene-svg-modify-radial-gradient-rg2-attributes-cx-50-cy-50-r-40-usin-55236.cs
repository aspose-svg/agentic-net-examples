// Task: Read scene.svg, modify radial gradient #rg2 attributes cx="50%" cy="50%" r="40%" using SetAttribute,
//       save scene_modified.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "scene.svg";
        const string outputFile = "scene_modified.svg";

        // Ensure the input SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <radialGradient id=""rg2"" cx=""0%"" cy=""0%"" r=""0%"">
      <stop offset=""0%"" stop-color=""red"" />
    </radialGradient>
  </defs>
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the radial gradient with id="rg2".
            Element radialGradient = document.QuerySelector("#rg2");
            if (radialGradient == null)
                throw new InvalidOperationException("Radial gradient with id 'rg2' not found.");

            // Update the required attributes using SetAttribute.
            radialGradient.SetAttribute("cx", "50%");
            radialGradient.SetAttribute("cy", "50%");
            radialGradient.SetAttribute("r", "40%");

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
