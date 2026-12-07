// Task: Load SVG, replace a CSS inline style color with a new RGBA transparent value, then save.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (relative to the working directory)
        string inputPath = "input.svg";
        // Path for the modified SVG output
        string outputPath = "output.svg";

        // Define the color value to find in inline style declarations
        string sourceColor = "grey";
        // Define the new RGBA transparent color value to replace it with
        string newColor = "rgba(255, 0, 0, 0.5)";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Iterate over all elements that have a 'style' attribute
            foreach (Element element in document.QuerySelectorAll("[style]"))
            {
                string style = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(style))
                    continue;

                List<string> updatedDeclarations = new List<string>();

                // Split the style attribute into individual CSS declarations
                foreach (string declaration in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] parts = declaration.Split(':', 2);
                    if (parts.Length != 2)
                    {
                        // Keep malformed declarations unchanged
                        updatedDeclarations.Add(declaration.Trim());
                        continue;
                    }

                    string property = parts[0].Trim();
                    string value = parts[1].Trim();

                    // Replace the color value if it matches the source color (case‑insensitive)
                    if (value.Equals(sourceColor, StringComparison.OrdinalIgnoreCase))
                    {
                        value = newColor;
                    }

                    updatedDeclarations.Add($"{property}: {value}");
                }

                // Write the updated style back to the element
                element.SetAttribute("style", string.Join("; ", updatedDeclarations));
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
