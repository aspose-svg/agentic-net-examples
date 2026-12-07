// Task: Load layout.svg, insert stop element into radial gradient #rgNew with offset 0 and stop-color
//       #ABCDEF via SetAttribute, save layout_step1.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string svgNamespace = "http://www.w3.org/2000/svg";
        const string inputFile = "layout.svg";
        const string outputFile = "layout_step1.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
  <defs>
    <radialGradient id='rgNew'></radialGradient>
  </defs>
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the radial gradient with id="rgNew"
            Element gradient = document.QuerySelector("radialGradient#rgNew");
            if (gradient == null)
                throw new InvalidOperationException("Radial gradient 'rgNew' was not found.");

            // Create a new <stop> element
            SVGStopElement stop = (SVGStopElement)document.CreateElementNS(svgNamespace, "stop");
            stop.SetAttribute("offset", "0");
            stop.SetAttribute("stop-color", "#ABCDEF");

            // Append the stop to the gradient
            gradient.AppendChild(stop);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine("Saved layout_step1.svg");
    }
}
