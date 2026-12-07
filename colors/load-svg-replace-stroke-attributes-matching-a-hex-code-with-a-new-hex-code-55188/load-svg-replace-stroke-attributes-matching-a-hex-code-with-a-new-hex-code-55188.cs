// Task: Load SVG, replace stroke attributes matching a hex code with a new hex code via SetAttribute, then
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Color to replace and the new color (hex notation)
        const string oldStrokeHex = "#336699";   // existing stroke value in the SVG
        const string newStrokeHex = "#FF0000";

        // Load the SVG document from file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all elements in the document
            NodeList allElements = document.QuerySelectorAll("*");

            // Iterate over each element and replace matching stroke attributes
            foreach (Element element in allElements)
            {
                string strokeValue = element.GetAttribute("stroke");
                if (!string.IsNullOrEmpty(strokeValue) &&
                    strokeValue.Equals(oldStrokeHex, StringComparison.OrdinalIgnoreCase))
                {
                    // Replace the stroke attribute using SetAttribute as required
                    element.SetAttribute("stroke", newStrokeHex);
                }
            }

            // Save the modified SVG to the output file
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
