// Task: Load an SVG, replace fill color #CCCCCC with fill color #333333 throughout the document, and save
//       SVG.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Iterate over every element in the document
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Replace fill attribute value if it matches the source color
                string fillAttr = element.GetAttribute("fill");
                if (!string.IsNullOrWhiteSpace(fillAttr) &&
                    fillAttr.Trim().Equals("#CCCCCC", StringComparison.OrdinalIgnoreCase))
                {
                    element.SetAttribute("fill", "#333333");
                }

                // Replace fill declaration inside an inline style attribute
                string style = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(style))
                    continue;

                List<string> updatedDeclarations = new List<string>();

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

                    if (property.Equals("fill", StringComparison.OrdinalIgnoreCase) &&
                        value.Equals("#CCCCCC", StringComparison.OrdinalIgnoreCase))
                    {
                        value = "#333333";
                    }

                    updatedDeclarations.Add($"{property}: {value}");
                }

                element.SetAttribute("style", string.Join("; ", updatedDeclarations));
            }

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
