// Task: Load an SVG, extract unique colors and generate an SVG palette displaying each color a square, then
//       save.

// Program.cs
using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output palette SVG file
        const string outputFile = "palette.svg";

        // Load the source SVG document
        using (SVGDocument sourceDoc = new SVGDocument(inputFile))
        {
            // Collect unique colors as normalized HEX strings
            var uniqueColors = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Iterate over every element in the document
            foreach (Element element in sourceDoc.QuerySelectorAll("*"))
            {
                // Helper to process a raw color string
                void ProcessColor(string raw)
                {
                    if (string.IsNullOrWhiteSpace(raw))
                        return;

                    raw = raw.Trim();

                    // Skip non‑paint values
                    if (raw.Equals("none", StringComparison.OrdinalIgnoreCase) ||
                        raw.Equals("currentColor", StringComparison.OrdinalIgnoreCase) ||
                        raw.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
                        return;

                    try
                    {
                        Color clr = Color.FromString(raw);
                        uniqueColors.Add(clr.ToRgbHexString());
                    }
                    catch
                    {
                        // Invalid color format – ignore
                    }
                }

                // Direct attributes
                ProcessColor(element.GetAttribute("fill"));
                ProcessColor(element.GetAttribute("stroke"));
                ProcessColor(element.GetAttribute("stop-color"));

                // Inline style attribute (e.g., "fill:#ff0000; stroke:rgb(0,0,0)")
                string style = element.GetAttribute("style");
                if (!string.IsNullOrWhiteSpace(style))
                {
                    foreach (string decl in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
                    {
                        string[] parts = decl.Split(':', 2);
                        if (parts.Length != 2) continue;

                        string property = parts[0].Trim().ToLowerInvariant();
                        string value = parts[1].Trim();

                        if (property == "fill" || property == "stroke" || property == "stop-color")
                            ProcessColor(value);
                    }
                }
            }

            // Build a simple palette SVG showing each color as a square
            const int squareSize = 30;
            const int margin = 5;
            const int columns = 10; // max squares per row

            int count = uniqueColors.Count;
            int rows = (int)Math.Ceiling(count / (double)columns);
            int width = columns * (squareSize + margin) + margin;
            int height = rows * (squareSize + margin) + margin;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\">");

            int index = 0;
            foreach (string hex in uniqueColors)
            {
                int col = index % columns;
                int row = index / columns;
                int x = margin + col * (squareSize + margin);
                int y = margin + row * (squareSize + margin);

                // Each square: filled with the color, black stroke for visibility
                sb.AppendLine($"  <rect x=\"{x}\" y=\"{y}\" width=\"{squareSize}\" height=\"{squareSize}\" fill=\"{hex}\" stroke=\"#000000\" stroke-width=\"1\"/>");
                index++;
            }

            sb.AppendLine("</svg>");

            // Create a new SVG document from the generated markup
            using (SVGDocument paletteDoc = new SVGDocument(sb.ToString(), "."))
            {
                // Save the palette SVG
                paletteDoc.Save(outputFile);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
