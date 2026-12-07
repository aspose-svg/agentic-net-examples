// Task: Open vector.svg, modify radial gradient #rg3 stop offsets to 0.2 and 0.8 using SetAttribute, save
//       vector_offsets.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "vector.svg";
        const string outputFile = "vector_offsets.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string sampleSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <defs>
    <radialGradient id='rg3'>
      <stop offset='0%' stop-color='red' />
      <stop offset='100%' stop-color='blue' />
    </radialGradient>
  </defs>
  <rect width='200' height='200' fill='url(#rg3)' />
</svg>";
            File.WriteAllText(inputFile, sampleSvg);
        }

        // Load the SVG file that contains the radial gradient #rg3
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the radialGradient element by its id
            Element gradient = document.QuerySelector("radialGradient#rg3");
            if (gradient == null)
                throw new InvalidOperationException("Radial gradient with id 'rg3' was not found.");

            // Update the offset attribute of the first two <stop> elements
            int index = 0;
            foreach (Element stop in gradient.QuerySelectorAll("stop"))
            {
                if (index == 0)
                    stop.SetAttribute("offset", "0.2");
                else if (index == 1)
                    stop.SetAttribute("offset", "0.8");
                else
                    break; // only the first two stops are required

                index++;
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
