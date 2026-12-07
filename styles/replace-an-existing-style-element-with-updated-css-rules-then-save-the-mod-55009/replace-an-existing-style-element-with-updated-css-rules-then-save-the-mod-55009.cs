// Task: Replace an existing <style> element with updated CSS rules, then save the modified SVG.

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

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Locate the first <style> element in the document
            Element styleElement = document.QuerySelector("style");
            if (styleElement == null)
            {
                Console.WriteLine("No <style> element found in the SVG.");
                return;
            }

            // New CSS rules to replace the existing ones
            string newCss = @"
                .shape { fill: #ff0000; stroke: #000000; stroke-width: 1; }
                .label { font-family: Arial; font-size: 12px; fill: #333333; }
            ";

            // Replace the content of the <style> element with the new rules
            styleElement.TextContent = newCss.Trim();

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
