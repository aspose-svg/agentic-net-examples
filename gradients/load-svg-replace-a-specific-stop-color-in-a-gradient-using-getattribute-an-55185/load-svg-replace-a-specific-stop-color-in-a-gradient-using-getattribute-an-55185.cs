// Task: Load SVG, replace a specific stop-color in a gradient using GetAttribute and SetAttribute, then
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Output SVG file
        const string outputPath = "output.svg";

        // The stop‑color value we want to replace and its new value
        const string oldColor = "#ff7f50";   // a color that actually exists in the input SVG
        const string newColor = "#FF0000";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all <stop> elements inside linear and radial gradients
            foreach (Element stop in document.QuerySelectorAll("linearGradient stop, radialGradient stop"))
            {
                // Read the current stop-color attribute
                string stopColor = stop.GetAttribute("stop-color");

                // If the attribute matches the target value, replace it
                if (!string.IsNullOrWhiteSpace(stopColor) &&
                    stopColor.Trim().Equals(oldColor, StringComparison.OrdinalIgnoreCase))
                {
                    stop.SetAttribute("stop-color", newColor);
                }
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
