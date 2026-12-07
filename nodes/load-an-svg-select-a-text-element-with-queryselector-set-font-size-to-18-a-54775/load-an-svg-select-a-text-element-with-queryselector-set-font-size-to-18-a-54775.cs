// Task: Load an SVG, select a text element with QuerySelector, set font-size to 18, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file (choose an existing file that contains a <text> element)
        string inputPath = "text.svg";
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select the first <text> element using a CSS selector
            Element element = document.QuerySelector("text");
            if (element == null)
            {
                Console.WriteLine("No <text> element found in the SVG.");
                return;
            }

            // Cast to SVGTextElement to access the Style property
            if (element is SVGTextElement textElement)
            {
                // Set the font size to 18 pixels
                textElement.Style.FontSize = "18px";
            }
            else
            {
                // Fallback: set the attribute directly if the cast fails
                element.SetAttribute("font-size", "18");
            }

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
