// Task: Load an SVG, replace gradient stop-color #FFAA00 with hexadecimal #00AAFF throughout the file, then
//       save.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a source SVG that contains the target stop-color #FFAA00
        const string sourceFile = "source.svg";
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <linearGradient id=""grad1"">
      <stop offset=""0%"" stop-color=""#FFAA00"" />
      <stop offset=""100%"" stop-color=""#00FF00"" />
    </linearGradient>
    <radialGradient id=""grad2"">
      <stop offset=""30%"" stop-color=""#FFAA00"" />
      <stop offset=""70%"" style=""stop-color:#123456; stop-opacity:1"" />
    </radialGradient>
  </defs>
  <rect x=""10"" y=""10"" width=""180"" height=""180"" fill=""url(#grad1)"" />
  <circle cx=""100"" cy=""100"" r=""50"" fill=""url(#grad2)"" />
</svg>";
        File.WriteAllText(sourceFile, svgContent);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // Define the color to replace and its new value
            const string oldColor = "#FFAA00";
            const string newColor = "#00AAFF";

            // Process all <stop> elements inside linear and radial gradients
            foreach (Element stop in document.QuerySelectorAll("linearGradient stop, radialGradient stop"))
            {
                // Replace stop-color written as an attribute
                string stopColor = stop.GetAttribute("stop-color");
                if (!string.IsNullOrWhiteSpace(stopColor) &&
                    stopColor.Trim().Equals(oldColor, StringComparison.OrdinalIgnoreCase))
                {
                    stop.SetAttribute("stop-color", newColor);
                }

                // Replace stop-color written inside a style attribute
                string style = stop.GetAttribute("style");
                if (!string.IsNullOrWhiteSpace(style))
                {
                    List<string> updated = new List<string>();
                    foreach (string decl in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
                    {
                        string[] parts = decl.Split(':', 2);
                        if (parts.Length != 2)
                        {
                            updated.Add(decl.Trim());
                            continue;
                        }

                        string property = parts[0].Trim();
                        string value = parts[1].Trim();

                        if (property.Equals("stop-color", StringComparison.OrdinalIgnoreCase) &&
                            value.Equals(oldColor, StringComparison.OrdinalIgnoreCase))
                        {
                            value = newColor;
                        }

                        updated.Add($"{property}: {value}");
                    }
                    stop.SetAttribute("style", string.Join("; ", updated));
                }
            }

            // Save the modified SVG
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
