// Task: Load SVG, replace stroke attributes of a specific color using GetAttribute and SetAttribute, then
//       save.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Define the stroke color to replace and the new color
            const string oldStroke = "black"; // existing stroke value in the SVG
            const string newStroke = "blue";  // replacement color

            // Iterate over every element in the document
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Read the current 'stroke' attribute value
                string strokeValue = element.GetAttribute("stroke");

                // If the attribute exists and matches the target color, replace it
                if (!string.IsNullOrEmpty(strokeValue) &&
                    strokeValue.Equals(oldStroke, StringComparison.OrdinalIgnoreCase))
                {
                    element.SetAttribute("stroke", newStroke);
                }
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
