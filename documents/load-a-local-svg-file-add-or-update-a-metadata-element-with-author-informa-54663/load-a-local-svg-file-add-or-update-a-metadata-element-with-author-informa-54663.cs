// Task: Load a local SVG file, add or update a metadata element with author information, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths to the input and output SVG files (relative to the working directory)
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // SVG namespace constant required for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Try to locate an existing <metadata> element
            Element metadata = document.QuerySelector("metadata");

            // If it does not exist, create a new one and append it to the root <svg> element
            if (metadata == null)
            {
                metadata = document.CreateElementNS(SvgNamespace, "metadata");
                document.RootElement.AppendChild(metadata);
            }

            // Add or update the author information as an attribute on the <metadata> element
            metadata.SetAttribute("author", "John Doe");

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
