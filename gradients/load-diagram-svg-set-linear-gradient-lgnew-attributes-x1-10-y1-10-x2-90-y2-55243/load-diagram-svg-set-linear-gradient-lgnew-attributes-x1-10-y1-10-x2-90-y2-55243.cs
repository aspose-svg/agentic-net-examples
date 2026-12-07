// Task: Load diagram.svg, set linear gradient #lgNew attributes x1="10%" y1="10%" x2="90%" y2="90%" via
//       SetAttribute, save diagram_attrs.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "diagram.svg";
        const string outputFile = "diagram_attrs.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <linearGradient id=""lgNew"" x1=""0%"" y1=""0%"" x2=""100%"" y2=""0%"">
      <stop offset=""0%"" stop-color=""red""/>
      <stop offset=""100%"" stop-color=""blue""/>
    </linearGradient>
  </defs>
  <rect width=""200"" height=""200"" fill=""url(#lgNew)""/>
</svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the linear gradient with id="lgNew"
            Element gradient = document.QuerySelector("#lgNew");
            if (gradient == null)
                throw new InvalidOperationException("Linear gradient with id 'lgNew' not found.");

            // Update the required attributes using SetAttribute
            gradient.SetAttribute("x1", "10%");
            gradient.SetAttribute("y1", "10%");
            gradient.SetAttribute("x2", "90%");
            gradient.SetAttribute("y2", "90%");

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine("Saved diagram_attrs.svg");
    }
}
