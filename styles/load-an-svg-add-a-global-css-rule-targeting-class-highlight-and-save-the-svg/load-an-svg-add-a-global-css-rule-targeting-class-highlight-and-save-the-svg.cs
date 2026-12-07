// Task: Load an SVG, add a global CSS rule targeting class .highlight, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Add the "highlight" class to an existing element (first <text> element)
            Element target = document.QuerySelector("text");
            if (target != null)
            {
                string existing = target.GetAttribute("class");
                string newClass = string.IsNullOrEmpty(existing) ? "highlight" : $"{existing} highlight";
                target.SetAttribute("class", newClass);
            }

            // Create a <style> element with the global CSS rule
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            styleElement.TextContent = ".highlight { fill: red; stroke: black; stroke-width: 2; }";

            // Append the <style> element to the root <svg> element
            document.RootElement.AppendChild(styleElement);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
