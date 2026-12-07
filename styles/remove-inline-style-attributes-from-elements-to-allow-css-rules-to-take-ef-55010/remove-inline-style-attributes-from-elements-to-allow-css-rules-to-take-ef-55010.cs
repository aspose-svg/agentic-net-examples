// Task: Remove inline style attributes from elements to allow CSS rules to take effect, then save SVG.

// Program.cs
using System;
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
            // Select every element in the document
            var allElements = document.QuerySelectorAll("*");

            // Iterate over the elements and clear any existing inline style attribute
            foreach (Element element in allElements)
            {
                if (element.HasAttribute("style"))
                {
                    // Set the inline style attribute to an empty string (removes its effect)
                    element.SetAttribute("style", "");
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
