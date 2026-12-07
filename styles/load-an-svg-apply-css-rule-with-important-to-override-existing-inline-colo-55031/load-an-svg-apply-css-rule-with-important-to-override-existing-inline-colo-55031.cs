// Task: Load an SVG, apply CSS rule with !important to override existing inline color, save SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file with the new CSS rule applied
        const string outputFile = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a <style> element in the SVG namespace
            Element style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");

            // CSS rule that uses !important to override any inline fill colors on <rect> elements
            style.TextContent = "rect { fill: blue !important; }";

            // Append the <style> element to the root <svg> element
            document.RootElement.AppendChild(style);

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
