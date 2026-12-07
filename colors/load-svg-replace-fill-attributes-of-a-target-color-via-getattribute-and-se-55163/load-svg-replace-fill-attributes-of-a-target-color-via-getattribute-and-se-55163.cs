// Task: Load SVG, replace fill attributes of a target color via GetAttribute and SetAttribute, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (relative to the working directory)
        const string inputPath = "input.svg";
        // Path for the modified SVG output
        const string outputPath = "output.svg";

        // Define the color to replace and its replacement (as written in the SVG)
        const string sourceFill = "#CCCCCC";   // example original fill color
        const string replacementFill = "#FF0000"; // new fill color

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Iterate over every element in the document
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Read the current 'fill' attribute value
                string fillValue = element.GetAttribute("fill");

                // If the attribute exists and matches the source color, replace it
                if (!string.IsNullOrWhiteSpace(fillValue) &&
                    fillValue.Equals(sourceFill, StringComparison.OrdinalIgnoreCase))
                {
                    element.SetAttribute("fill", replacementFill);
                }
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
