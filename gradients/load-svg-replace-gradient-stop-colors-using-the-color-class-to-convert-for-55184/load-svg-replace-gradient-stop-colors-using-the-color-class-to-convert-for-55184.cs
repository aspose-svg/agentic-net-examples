// Task: Load SVG, replace gradient stop colors using the Color class to convert formats, then save.

// Program.cs
using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;

// Alias the Aspose.Svg.Drawing.Color to avoid conflict with System.Drawing.Color
using Color = Aspose.Svg.Drawing.Color;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Map existing gradient stop colours to new ones.
        var palette = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // source colour (any format) => replacement colour (hex)
            ["#ff7f50"] = "#ff7043",   // coral -> orange‑red
            ["#1e90ff"] = "#0277bd",   // dodgerblue -> teal
            ["#ffffff"] = "#f06292",   // white -> pink
            ["#2e8b57"] = "#00ff00"    // sea‑green -> bright green
        };

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Process all <stop> elements inside linear and radial gradients
            foreach (Element stop in document.QuerySelectorAll("linearGradient stop, radialGradient stop"))
            {
                // ----- stop-color attribute -----
                string stopColorAttr = stop.GetAttribute("stop-color");
                if (!string.IsNullOrWhiteSpace(stopColorAttr))
                {
                    Color srcColor = Color.FromString(stopColorAttr.Trim());

                    foreach (var kvp in palette)
                    {
                        Color srcKey = Color.FromString(kvp.Key);
                        if (srcColor.ToRgbHexString()
                                   .Equals(srcKey.ToRgbHexString(), StringComparison.OrdinalIgnoreCase))
                        {
                            stop.SetAttribute("stop-color", kvp.Value);
                            break;
                        }
                    }
                }

                // ----- stop-color inside inline style -----
                string style = stop.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(style))
                    continue;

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

                    if (property.Equals("stop-color", StringComparison.OrdinalIgnoreCase))
                    {
                        Color srcColor = Color.FromString(value);
                        foreach (var kvp in palette)
                        {
                            Color srcKey = Color.FromString(kvp.Key);
                            if (srcColor.ToRgbHexString()
                                       .Equals(srcKey.ToRgbHexString(), StringComparison.OrdinalIgnoreCase))
                            {
                                value = kvp.Value;
                                break;
                            }
                        }
                    }

                    updatedDeclarations.Add($"{property}: {value}");
                }

                stop.SetAttribute("style", string.Join("; ", updatedDeclarations));
            }

            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
