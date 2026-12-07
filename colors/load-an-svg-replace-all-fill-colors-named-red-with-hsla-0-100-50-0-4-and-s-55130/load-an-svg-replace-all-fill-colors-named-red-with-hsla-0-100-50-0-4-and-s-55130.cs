// Task: Load an SVG, replace all fill colors named red with HSLA 0,100%,50%,0.4, and save the updated SVG.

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

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Iterate over every element in the SVG
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // ----- Replace fill attribute value "red" -----
                string fillAttr = element.GetAttribute("fill");
                if (!string.IsNullOrWhiteSpace(fillAttr) &&
                    fillAttr.Trim().Equals("red", StringComparison.OrdinalIgnoreCase))
                {
                    element.SetAttribute("fill", "hsla(0,100%,50%,0.4)");
                }

                // ----- Replace fill declaration inside inline style -----
                string style = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(style))
                    continue;

                List<string> updatedDeclarations = new List<string>();

                // Split the style attribute into individual declarations
                foreach (string declaration in style.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] parts = declaration.Split(':', 2);
                    if (parts.Length != 2)
                    {
                        // Keep malformed declaration unchanged
                        updatedDeclarations.Add(declaration.Trim());
                        continue;
                    }

                    string property = parts[0].Trim();
                    string value = parts[1].Trim();

                    // If the property is "fill" and its value is "red", replace it
                    if (property.Equals("fill", StringComparison.OrdinalIgnoreCase) &&
                        value.Equals("red", StringComparison.OrdinalIgnoreCase))
                    {
                        value = "hsla(0,100%,50%,0.4)";
                    }

                    updatedDeclarations.Add($"{property}: {value}");
                }

                // Write the updated style back to the element
                element.SetAttribute("style", string.Join("; ", updatedDeclarations));
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
