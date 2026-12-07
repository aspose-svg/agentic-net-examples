// Task: Load an SVG, extract unique colors from attributes, styles, and gradients, and save as JSON report.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;   // Color class

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output JSON report file
        const string outputFile = "colors.json";

        // Set to store unique colors (normalized to HEX)
        var uniqueColors = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Iterate over every element in the document
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Check direct color attributes
                ExtractColorFromAttribute(element, "fill", uniqueColors);
                ExtractColorFromAttribute(element, "stroke", uniqueColors);
                ExtractColorFromAttribute(element, "stop-color", uniqueColors);

                // Check inline style declarations
                string style = element.GetAttribute("style");
                if (!string.IsNullOrWhiteSpace(style))
                {
                    foreach (string declaration in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
                    {
                        string[] parts = declaration.Split(':', 2);
                        if (parts.Length != 2) continue;

                        string property = parts[0].Trim();
                        string value = parts[1].Trim();

                        if (property.Equals("fill", StringComparison.OrdinalIgnoreCase) ||
                            property.Equals("stroke", StringComparison.OrdinalIgnoreCase) ||
                            property.Equals("stop-color", StringComparison.OrdinalIgnoreCase))
                        {
                            TryAddColor(value, uniqueColors);
                        }
                    }
                }
            }
        }

        // Serialize the unique colors to JSON (array of strings)
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(new List<string>(uniqueColors), options);
        File.WriteAllText(outputFile, json);

        Console.WriteLine($"Saved {outputFile}");
    }

    // Reads a specific attribute and tries to add its color value
    private static void ExtractColorFromAttribute(Element element, string attributeName, HashSet<string> set)
    {
        string value = element.GetAttribute(attributeName);
        if (!string.IsNullOrWhiteSpace(value))
        {
            TryAddColor(value, set);
        }
    }

    // Normalizes a color string and adds it to the set if it represents a visible color
    private static void TryAddColor(string rawValue, HashSet<string> set)
    {
        string value = rawValue.Trim();

        // Skip non‑color paint values
        if (value.Equals("none", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("currentColor", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            // Parse the color using Aspose.Svg.Drawing.Color and store as HEX
            Color color = Color.FromString(value);
            set.Add(color.ToRgbHexString());
        }
        catch
        {
            // If parsing fails, ignore the value
        }
    }
}
