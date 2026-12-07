// Task: Read scene.svg, query radial gradient #radial1, update second stop offset to 0.75 using
//       SetAttribute, write modified.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "scene.svg";
        const string outputFile = "modified.svg";

        // Ensure the input SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <radialGradient id=""radial1"">
      <stop offset=""0%"" stop-color=""red"" />
      <stop offset=""50%"" stop-color=""blue"" />
    </radialGradient>
  </defs>
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the radial gradient with id="radial1".
            Element gradient = document.QuerySelector("radialGradient#radial1");
            if (gradient == null)
                throw new InvalidOperationException("Gradient 'radial1' was not found.");

            // Locate the second <stop> element inside the gradient.
            int index = 0;
            Element secondStop = null;
            foreach (Element stop in gradient.QuerySelectorAll("stop"))
            {
                if (index == 1) // second stop (0‑based)
                {
                    secondStop = stop;
                    break;
                }
                index++;
            }

            if (secondStop == null)
                throw new InvalidOperationException("The gradient does not contain a second stop element.");

            // Update the offset attribute of the second stop to 0.75.
            secondStop.SetAttribute("offset", "0.75");

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
