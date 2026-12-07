// Task: Load SVG, replace gradient stop-color values matching a given color via GetAttribute and
//       SetAttribute, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Source color to replace (as it appears in the SVG) and the new value.
        const string sourceColor = "#ff7f50";
        const string replacementColor = "#ff0000";

        // Load the SVG file from the current working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find all <stop> elements inside linear and radial gradients.
            foreach (Element stop in document.QuerySelectorAll("linearGradient stop, radialGradient stop"))
            {
                // Read the stop-color attribute.
                string stopColor = stop.GetAttribute("stop-color");

                // If the attribute matches the source color, replace it.
                if (!string.IsNullOrWhiteSpace(stopColor) &&
                    stopColor.Trim().Equals(sourceColor, StringComparison.OrdinalIgnoreCase))
                {
                    stop.SetAttribute("stop-color", replacementColor);
                }
            }

            // Save the modified SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
