// Task: Load an SVG, find all <text> elements by tag name, set fill to #336699, and save the modified
//       document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Root <svg> element
            SVGSVGElement root = document.RootElement;

            // Find all <text> elements
            NodeList textNodes = root.QuerySelectorAll("text");

            // Apply an inline fill style that overrides stylesheet rules
            foreach (Node node in textNodes)
            {
                if (node is SVGTextElement textElement)
                {
                    textElement.Style.SetProperty("fill", "#336699", string.Empty);
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
