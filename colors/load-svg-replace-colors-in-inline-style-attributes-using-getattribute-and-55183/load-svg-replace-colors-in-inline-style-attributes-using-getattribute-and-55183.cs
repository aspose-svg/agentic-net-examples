// Task: Load SVG, replace colors in inline style attributes using GetAttribute and SetAttribute, then save.

// Program.cs
using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the SVG document from the input file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Define which source colors to replace and their replacements
            // This example replaces "grey" (case‑insensitive) with "#ff0000" (red)
            Dictionary<string, string> palette = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["grey"] = "#ff0000"
            };

            // Iterate over every element in the SVG
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Get the inline style attribute (if any)
                string style = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(style))
                    continue; // No inline style to process

                // Split the style into individual declarations
                List<string> updatedDeclarations = new List<string>();
                foreach (string declaration in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    // Split each declaration into property and value
                    string[] parts = declaration.Split(':', 2);
                    if (parts.Length != 2)
                    {
                        // Keep malformed declarations unchanged
                        updatedDeclarations.Add(declaration.Trim());
                        continue;
                    }

                    string property = parts[0].Trim();
                    string value = parts[1].Trim();

                    // If the property is a color-bearing one and the value matches the palette, replace it
                    if ((property.Equals("fill", StringComparison.OrdinalIgnoreCase) ||
                         property.Equals("stroke", StringComparison.OrdinalIgnoreCase) ||
                         property.Equals("stop-color", StringComparison.OrdinalIgnoreCase)) &&
                        palette.TryGetValue(value, out string replacement))
                    {
                        value = replacement;
                    }

                    // Re‑assemble the declaration
                    updatedDeclarations.Add($"{property}: {value}");
                }

                // Write the updated style back to the element
                element.SetAttribute("style", string.Join("; ", updatedDeclarations));
            }

            // Save the modified SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
