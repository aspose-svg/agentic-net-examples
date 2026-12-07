// Task: Load a local SVG, set the title text to "Updated diagram", and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths to the input and output SVG files (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Try to find an existing <title> element
            Element titleElement = document.QuerySelector("title");

            // If there is no <title>, create one and insert it as the first child of the root <svg>
            if (titleElement == null)
            {
                const string SvgNamespace = "http://www.w3.org/2000/svg";
                titleElement = document.CreateElementNS(SvgNamespace, "title");
                document.RootElement.InsertBefore(titleElement, document.RootElement.FirstChild);
            }

            // Set the title text
            titleElement.TextContent = "Updated diagram";

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
