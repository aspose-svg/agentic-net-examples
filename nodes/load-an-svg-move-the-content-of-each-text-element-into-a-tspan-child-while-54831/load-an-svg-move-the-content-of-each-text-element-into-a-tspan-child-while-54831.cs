// Task: Load an SVG, move the content of each text element into a tspan child while retaining the parent
//       text element, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the edited SVG output
        const string outputPath = "output.svg";
        // SVG namespace required for creating new elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select all <text> elements in the document
            var textElements = document.QuerySelectorAll("text");

            foreach (Element element in textElements)
            {
                // Cast to SVGTextElement – only process if the cast succeeds
                if (element is SVGTextElement textElement)
                {
                    // Preserve the original text content
                    string originalContent = textElement.TextContent ?? string.Empty;

                    // Skip empty text elements
                    if (originalContent.Length == 0)
                        continue;

                    // Clear the text content of the parent <text> element
                    textElement.TextContent = string.Empty;

                    // Create a new <tspan> element in the SVG namespace
                    SVGTSpanElement tspan = (SVGTSpanElement)document.CreateElementNS(SvgNamespace, "tspan");
                    // Set the preserved text as the content of the <tspan>
                    tspan.TextContent = originalContent;

                    // Append the <tspan> as a child of the original <text> element
                    textElement.AppendChild(tspan);
                }
            }

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
