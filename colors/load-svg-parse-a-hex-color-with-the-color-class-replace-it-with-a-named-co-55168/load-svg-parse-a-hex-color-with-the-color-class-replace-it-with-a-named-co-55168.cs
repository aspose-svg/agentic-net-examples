// Task: Load SVG, parse a hex color with the Color class, replace it with a named color, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the sandbox)
        string inputPath = "input.svg";
        // Path for the modified SVG output
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all elements in the document
            var allElements = document.QuerySelectorAll("*");

            foreach (Element element in allElements)
            {
                // Process 'fill' attribute if it contains a HEX color
                string fill = element.GetAttribute("fill");
                if (!string.IsNullOrEmpty(fill) && fill.StartsWith("#", StringComparison.Ordinal))
                {
                    // Parse the HEX color
                    Color color = Color.FromString(fill);
                    // Get the CSS name for the color (e.g., "red")
                    string name = color.ToName();
                    if (!string.IsNullOrEmpty(name))
                    {
                        element.SetAttribute("fill", name);
                    }
                }

                // Process 'stroke' attribute if it contains a HEX color
                string stroke = element.GetAttribute("stroke");
                if (!string.IsNullOrEmpty(stroke) && stroke.StartsWith("#", StringComparison.Ordinal))
                {
                    Color color = Color.FromString(stroke);
                    string name = color.ToName();
                    if (!string.IsNullOrEmpty(name))
                    {
                        element.SetAttribute("stroke", name);
                    }
                }
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
