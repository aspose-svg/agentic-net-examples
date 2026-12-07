// Task: Open artwork.svg, select linear gradient #gradientX via QuerySelector, modify first stop offset to
//       0.25 with SetAttribute, save result.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a minimal SVG file with a linear gradient #gradientX.
        const string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <defs>
    <linearGradient id=""gradientX"">
      <stop offset=""0%"" stop-color=""red"" />
      <stop offset=""100%"" stop-color=""blue"" />
    </linearGradient>
  </defs>
  <rect width=""200"" height=""200"" fill=""url(#gradientX)"" />
</svg>";
        File.WriteAllText("artwork.svg", svgContent);

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument("artwork.svg"))
        {
            // Select the linear gradient element by its ID.
            Element gradient = document.QuerySelector("#gradientX");
            if (gradient == null)
                throw new InvalidOperationException("Gradient #gradientX not found.");

            // Select the first <stop> child of the gradient.
            Element firstStop = gradient.QuerySelector("stop");
            if (firstStop == null)
                throw new InvalidOperationException("No <stop> element found inside the gradient.");

            // Modify the offset attribute of the first stop.
            firstStop.SetAttribute("offset", "0.25");

            // Save the modified SVG.
            document.Save("result.svg");
        }

        Console.WriteLine("Saved result.svg");
    }
}
