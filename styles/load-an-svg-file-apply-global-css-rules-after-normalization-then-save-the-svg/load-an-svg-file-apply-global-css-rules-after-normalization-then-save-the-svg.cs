// Task: Load an SVG file, apply global CSS rules after normalization, then save the SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Path for the resulting SVG file
        const string outputFile = "output.svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a <style> element in the SVG namespace
            var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            // Define global CSS rules (example: style all <rect> elements)
            style.TextContent = "rect { fill: blue; stroke: black; stroke-width: 2; }";

            // Append the style element to the root <svg> element
            document.RootElement.AppendChild(style);

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
