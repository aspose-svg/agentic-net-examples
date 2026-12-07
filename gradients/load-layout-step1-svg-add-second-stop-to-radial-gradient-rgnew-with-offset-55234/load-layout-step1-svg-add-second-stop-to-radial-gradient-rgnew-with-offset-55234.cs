// Task: Load layout_step1.svg, add second stop to radial gradient #rgNew with offset 1 and stop-color
//       #FEDCBA using SetAttribute, save layout_final.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string InputFile = "layout_step1.svg";
        const string OutputFile = "layout_final.svg";

        // Ensure the source SVG exists. Create a minimal example if it does not.
        if (!File.Exists(InputFile))
        {
            string minimalSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <defs>
    <radialGradient id='rgNew'>
      <stop offset='0%' stop-color='blue' />
    </radialGradient>
  </defs>
</svg>";
            File.WriteAllText(InputFile, minimalSvg);
        }

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(InputFile))
        {
            // Locate the radial gradient with id="rgNew".
            Element gradient = document.QuerySelector("radialGradient#rgNew");
            if (gradient == null)
                throw new InvalidOperationException("Radial gradient '#rgNew' not found.");

            // Create a new <stop> element.
            SVGStopElement newStop = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");

            // Set required attributes using SetAttribute as the task specifies.
            newStop.SetAttribute("offset", "1");
            newStop.SetAttribute("stop-color", "#FEDCBA");

            // Append the new stop to the gradient.
            gradient.AppendChild(newStop);

            // Save the modified SVG.
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
