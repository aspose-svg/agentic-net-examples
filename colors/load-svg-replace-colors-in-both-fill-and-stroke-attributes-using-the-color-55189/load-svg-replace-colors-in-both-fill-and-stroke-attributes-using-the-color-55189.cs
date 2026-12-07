// Task: Load SVG, replace colors in both fill and stroke attributes using the Color class conversion, then
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select every element in the document.
            NodeList allElements = document.RootElement.QuerySelectorAll("*");

            // Define replacement colors.
            Color fillReplacement   = Color.FromRgb(255, 0, 0); // red
            Color strokeReplacement = Color.FromRgb(0, 0, 255); // blue

            // Iterate over all elements and replace fill / stroke values.
            foreach (Element element in allElements)
            {
                // ----- Fill attribute -----
                string fill = element.GetAttribute("fill");
                if (!string.IsNullOrEmpty(fill) && fill != "none" && !fill.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
                {
                    // Parse the original color (throws if not a valid CSS color).
                    // The parsed value is not used further; we only demonstrate conversion.
                    Color _ = Color.FromString(fill);

                    // Set the new fill color using the Color class conversion to a HEX string.
                    element.SetAttribute("fill", fillReplacement.ToRgbHexString());
                }

                // ----- Stroke attribute -----
                string stroke = element.GetAttribute("stroke");
                if (!string.IsNullOrEmpty(stroke) && stroke != "none" && !stroke.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
                {
                    // Parse the original color.
                    Color _ = Color.FromString(stroke);

                    // Set the new stroke color.
                    element.SetAttribute("stroke", strokeReplacement.ToRgbHexString());
                }
            }

            // Save the modified SVG.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
