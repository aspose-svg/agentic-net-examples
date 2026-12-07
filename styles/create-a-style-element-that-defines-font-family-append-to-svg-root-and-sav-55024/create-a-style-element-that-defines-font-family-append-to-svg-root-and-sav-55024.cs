// Task: Create a style element that defines font-family, append to SVG root, and save document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the existing SVG file to modify
        const string inputPath = "input.svg";
        // Path for the resulting SVG file
        const string outputPath = "output.svg";

        // SVG namespace URI
        const string svgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a <style> element in the SVG namespace
            Element styleElement = document.CreateElementNS(svgNamespace, "style");

            // Define a CSS rule that sets the default font-family
            styleElement.TextContent = "text { font-family: Arial, Helvetica, sans-serif; }";

            // Append the <style> element to the root <svg>
            root.AppendChild(styleElement);

            // Save the modified document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
