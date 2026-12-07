// Task: Load SVG, replace fill attributes matching a hex code with a new hex code via SetAttribute, then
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
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Hex colors to replace: source -> target
        const string sourceHex = "#CCCCCC";
        const string targetHex = "#FF0000";

        // Load the SVG document from the input file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select all elements in the document
            NodeList allElements = document.QuerySelectorAll("*");

            // Iterate over each element and replace matching fill attributes
            foreach (Element element in allElements)
            {
                // Check if the element has a 'fill' attribute
                if (element.HasAttribute("fill"))
                {
                    // Get the current fill value
                    string fillValue = element.GetAttribute("fill");

                    // If it matches the source hex code (case‑insensitive), replace it
                    if (string.Equals(fillValue, sourceHex, StringComparison.OrdinalIgnoreCase))
                    {
                        element.SetAttribute("fill", targetHex);
                    }
                }
            }

            // Save the modified SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
