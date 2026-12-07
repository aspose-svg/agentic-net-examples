// Task: Load an SVG, create a text element with a specific font family, add to root, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Paths to the input and output SVG files (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // SVG namespace required for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a new <text> element in the SVG namespace
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");

            // Position the text (example coordinates)
            text.SetAttribute("x", "20");
            text.SetAttribute("y", "40");

            // Set the desired font family via the style object
            text.Style.FontFamily = "Arial";

            // Optional: set other style properties (e.g., font size and fill color)
            text.Style.FontSize = "24px";
            text.SetAttribute("fill", "black");

            // Define the text content
            text.TextContent = "Sample Text";

            // Append the new text element to the root <svg>
            root.AppendChild(text);

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
