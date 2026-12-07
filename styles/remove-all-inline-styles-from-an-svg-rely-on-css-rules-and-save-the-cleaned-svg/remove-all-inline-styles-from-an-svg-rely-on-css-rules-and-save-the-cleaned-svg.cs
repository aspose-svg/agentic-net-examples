// Task: Remove all inline styles from an SVG, rely on CSS rules, and save the cleaned SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "cleaned.svg";

        // Load the SVG document from the input file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select every element in the document
            var allElements = document.QuerySelectorAll("*");

            // Remove the inline 'style' attribute from each element that has it
            foreach (Element element in allElements)
            {
                if (element.HasAttribute("style"))
                {
                    element.RemoveAttribute("style");
                }
            }

            // Save the cleaned SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
