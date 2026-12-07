// Task: Load an SVG file, apply global CSS rules to all elements, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a <style> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");

            // Define a global CSS rule that applies to every element
            styleElement.TextContent = "* { fill: navy; stroke: #222222; stroke-width: 2; }";

            // Append the <style> element to the root <svg> element
            document.RootElement.AppendChild(styleElement);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine("Saved output.svg");
    }
}
