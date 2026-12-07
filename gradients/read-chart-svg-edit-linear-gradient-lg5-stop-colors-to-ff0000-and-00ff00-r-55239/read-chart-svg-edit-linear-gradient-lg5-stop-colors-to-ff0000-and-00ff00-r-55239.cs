// Task: Read chart.svg, edit linear gradient #lg5 stop colors to #FF0000 and #00FF00 respectively via
//       SetAttribute, save chart_colors.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "chart.svg";
        const string outputFile = "chart_colors.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100"">
  <defs>
    <linearGradient id=""lg5"">
      <stop offset=""0%"" stop-color=""#000000"" />
      <stop offset=""100%"" stop-color=""#FFFFFF"" />
    </linearGradient>
  </defs>
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the source SVG file.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the linear gradient with id="lg5".
            Element gradient = document.QuerySelector("#lg5");
            if (gradient == null)
                throw new InvalidOperationException("Linear gradient with id 'lg5' not found.");

            // Update the first two <stop> elements.
            int index = 0;
            foreach (Element stop in gradient.QuerySelectorAll("stop"))
            {
                if (index == 0)
                    stop.SetAttribute("stop-color", "#FF0000"); // first stop → red
                else if (index == 1)
                    stop.SetAttribute("stop-color", "#00FF00"); // second stop → green

                index++;
                if (index >= 2) break;
            }

            // Save the edited SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
