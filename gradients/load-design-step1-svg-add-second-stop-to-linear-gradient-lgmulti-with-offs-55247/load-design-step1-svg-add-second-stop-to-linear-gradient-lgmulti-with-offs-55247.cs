// Task: Load design_step1.svg, add second stop to linear gradient #lgMulti with offset 0.5 and color #777777
//       using SetAttribute, save design_step2.svg.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string InputFile = "design_step1.svg";
        const string OutputFile = "design_step2.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(InputFile))
        {
            string minimalSvg = $@"<svg xmlns=""{SvgNamespace}"" width=""200"" height=""200"">
  <defs>
    <linearGradient id=""lgMulti"">
      <stop offset=""0%"" stop-color=""#111111"" />
    </linearGradient>
  </defs>
</svg>";
            using (var doc = new SVGDocument(minimalSvg, "."))
            {
                doc.Save(InputFile);
            }
        }

        // Load the source SVG file
        using (SVGDocument document = new SVGDocument(InputFile))
        {
            // Find the linear gradient with id="lgMulti"
            Element gradientElement = document.QuerySelector("#lgMulti");
            if (gradientElement == null)
                throw new InvalidOperationException("Linear gradient with id 'lgMulti' not found.");

            // Create a new <stop> element
            Element newStop = document.CreateElementNS(SvgNamespace, "stop");
            newStop.SetAttribute("offset", "0.5");
            newStop.SetAttribute("stop-color", "#777777");

            // Append the new stop to the gradient
            gradientElement.AppendChild(newStop);

            // Save the modified SVG
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
