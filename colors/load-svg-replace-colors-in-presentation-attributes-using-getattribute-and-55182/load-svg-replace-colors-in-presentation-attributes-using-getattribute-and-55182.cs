// Task: Load SVG, replace colors in presentation attributes using GetAttribute and SetAttribute, then save.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Define colors to replace (case‑insensitive).
            var palette = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["grey"] = "#ff0000",      // replace grey with red
                ["#cccccc"] = "#00ff00",   // replace light gray with green
                ["black"] = "#0000ff"      // replace black with blue
            };

            // Iterate over every element in the document.
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Check and replace the 'fill' attribute.
                string fill = element.GetAttribute("fill");
                if (!string.IsNullOrWhiteSpace(fill) && palette.TryGetValue(fill.Trim(), out string newFill))
                {
                    element.SetAttribute("fill", newFill);
                }

                // Check and replace the 'stroke' attribute.
                string stroke = element.GetAttribute("stroke");
                if (!string.IsNullOrWhiteSpace(stroke) && palette.TryGetValue(stroke.Trim(), out string newStroke))
                {
                    element.SetAttribute("stroke", newStroke);
                }

                // Check and replace the 'stop-color' attribute (used in gradients).
                string stopColor = element.GetAttribute("stop-color");
                if (!string.IsNullOrWhiteSpace(stopColor) && palette.TryGetValue(stopColor.Trim(), out string newStop))
                {
                    element.SetAttribute("stop-color", newStop);
                }
            }

            // Save the modified SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
