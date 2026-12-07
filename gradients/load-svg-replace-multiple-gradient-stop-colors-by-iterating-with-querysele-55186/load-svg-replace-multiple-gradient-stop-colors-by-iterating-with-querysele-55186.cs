// Task: Load SVG, replace multiple gradient stop colors by iterating with QuerySelectorAll and SetAttribute,
//       then save.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Define old‑to‑new stop‑color mappings (case‑insensitive)
        var palette = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Colors that actually exist in the input SVG gradient stops
            ["#ff7f50"] = "#00ff00", // replace coral with green
            ["#1e90ff"] = "#ff00ff", // replace dodgerblue with magenta
            ["#ffffff"] = "#000000", // replace white with black
            ["#2e8b57"] = "#ff0000"  // replace sea‑green with red
        };

        // Load the SVG file that contains gradient definitions
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select all <stop> elements inside linear and radial gradients
            foreach (Element stop in document.QuerySelectorAll("linearGradient stop, radialGradient stop"))
            {
                // Replace stop-color written as an attribute
                string stopColor = stop.GetAttribute("stop-color");
                if (!string.IsNullOrWhiteSpace(stopColor) &&
                    palette.TryGetValue(stopColor.Trim(), out string replacement))
                {
                    stop.SetAttribute("stop-color", replacement);
                }

                // Replace stop-color written inside an inline style declaration
                string style = stop.GetAttribute("style");
                if (!string.IsNullOrWhiteSpace(style))
                {
                    var updatedDeclarations = new List<string>();
                    foreach (string declaration in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
                    {
                        string[] parts = declaration.Split(':', 2);
                        if (parts.Length != 2)
                        {
                            updatedDeclarations.Add(declaration.Trim());
                            continue;
                        }

                        string property = parts[0].Trim();
                        string value = parts[1].Trim();

                        if (property.Equals("stop-color", StringComparison.OrdinalIgnoreCase) &&
                            palette.TryGetValue(value, out string styleReplacement))
                        {
                            value = styleReplacement;
                        }

                        updatedDeclarations.Add($"{property}: {value}");
                    }

                    stop.SetAttribute("style", string.Join("; ", updatedDeclarations));
                }
            }

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
