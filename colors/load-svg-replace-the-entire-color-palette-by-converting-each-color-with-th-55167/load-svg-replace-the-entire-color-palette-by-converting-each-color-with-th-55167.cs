// Task: Load SVG, replace the entire color palette by converting each color with the Color class, then save.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Attributes that can hold color values
            string[] colorAttributes = { "fill", "stroke", "stop-color" };

            // Walk through every element in the document
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Replace colors expressed as attributes
                foreach (string attr in colorAttributes)
                {
                    string value = element.GetAttribute(attr);
                    if (string.IsNullOrWhiteSpace(value))
                        continue;

                    // Skip non‑color values such as 'none' or paint server references
                    if (value.StartsWith("none", StringComparison.OrdinalIgnoreCase) ||
                        value.StartsWith("url", StringComparison.OrdinalIgnoreCase))
                        continue;

                    // Parse the original color and write it back as a normalized HEX string
                    Color color = Color.FromString(value);
                    string newValue = color.ToRgbHexString();
                    element.SetAttribute(attr, newValue);
                }

                // Replace colors that appear inside an inline style attribute
                string style = element.GetAttribute("style");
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

                        // Process only the known color properties
                        if (Array.Exists(colorAttributes, a => a.Equals(property, StringComparison.OrdinalIgnoreCase)))
                        {
                            if (!value.StartsWith("none", StringComparison.OrdinalIgnoreCase) &&
                                !value.StartsWith("url", StringComparison.OrdinalIgnoreCase))
                            {
                                Color color = Color.FromString(value);
                                value = color.ToRgbHexString();
                            }
                        }

                        updatedDeclarations.Add($"{property}: {value}");
                    }

                    element.SetAttribute("style", string.Join("; ", updatedDeclarations));
                }
            }

            // Save the recolored SVG back to the working directory
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
