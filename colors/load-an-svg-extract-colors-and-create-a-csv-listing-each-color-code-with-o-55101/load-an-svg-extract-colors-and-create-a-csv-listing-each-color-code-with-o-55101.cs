// Task: Load an SVG, extract colors and create a CSV listing each color code with occurrence count, then
//       save.

// Program.cs
// Loads an SVG file, extracts all visible colors, counts their occurrences,
// and writes the result to a CSV file.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Output CSV file
        const string outputFile = "colors.csv";

        // Dictionary to hold normalized color string -> occurrence count
        var colorCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select every element in the document
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Helper to process a raw color value string
                void ProcessColorString(string raw)
                {
                    if (string.IsNullOrWhiteSpace(raw))
                        return;

                    raw = raw.Trim();

                    // Skip non‑color paint values
                    if (raw.Equals("none", StringComparison.OrdinalIgnoreCase) ||
                        raw.Equals("currentColor", StringComparison.OrdinalIgnoreCase) ||
                        raw.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
                        return;

                    // Parse the color; if parsing fails an exception is thrown – ignore such values
                    try
                    {
                        Color color = Color.FromString(raw);
                        string normalized = color.Alpha < 1.0f
                            ? color.ToRgbaHexString()
                            : color.ToRgbHexString();

                        if (colorCounts.ContainsKey(normalized))
                            colorCounts[normalized]++;
                        else
                            colorCounts[normalized] = 1;
                    }
                    catch
                    {
                        // Invalid color string – ignore
                    }
                }

                // Direct color attributes
                ProcessColorString(element.GetAttribute("fill"));
                ProcessColorString(element.GetAttribute("stroke"));
                ProcessColorString(element.GetAttribute("stop-color"));

                // Inline style attribute may contain multiple declarations
                string style = element.GetAttribute("style");
                if (!string.IsNullOrWhiteSpace(style))
                {
                    // Split declarations like "stroke: grey; fill:#ff0000"
                    string[] declarations = style.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string decl in declarations)
                    {
                        string[] parts = decl.Split(new[] { ':' }, 2);
                        if (parts.Length != 2) continue;

                        string property = parts[0].Trim().ToLowerInvariant();
                        string value = parts[1].Trim();

                        // Only interested in color‑related properties
                        if (property == "fill" || property == "stroke" || property == "stop-color")
                            ProcessColorString(value);
                    }
                }
            }
        }

        // Write the CSV file: header + one line per color
        using (var writer = new StreamWriter(outputFile))
        {
            writer.WriteLine("Color,Count");
            foreach (var kvp in colorCounts)
            {
                writer.WriteLine($"{kvp.Key},{kvp.Value}");
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
