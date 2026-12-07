// Task: Open design.svg, add stop child to gradient #lg2 with offset 0.5 and stop-color #123456 using
//       SetAttribute, save design_updated.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "design.svg";
        const string outputFile = "design_updated.svg";

        // If the input SVG does not exist, create a minimal one containing a gradient with id="lg2"
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <defs>
    <linearGradient id='lg2'>
      <stop offset='0%' stop-color='#000000' />
    </linearGradient>
  </defs>
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the gradient element with id="lg2"
            Element gradient = document.QuerySelector("#lg2");
            if (gradient == null)
                throw new InvalidOperationException("Gradient with id 'lg2' was not found in the SVG.");

            // Create a new <stop> element in the SVG namespace
            const string svgNamespace = "http://www.w3.org/2000/svg";
            Element stop = document.CreateElementNS(svgNamespace, "stop");

            // Set required attributes using SetAttribute as the task requires
            stop.SetAttribute("offset", "0.5");
            stop.SetAttribute("stop-color", "#123456");

            // Append the new stop element to the gradient
            gradient.AppendChild(stop);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine("Saved design_updated.svg");
    }
}
