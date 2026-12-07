// Task: Load an SVG file from a stream, modify its title element, and save as streamed_modified.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file
        const string outputFile = "streamed_modified.svg";
        // SVG namespace URI required for creating new elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Open a read‑only file stream and load the SVG document from it
        using (FileStream stream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        using (SVGDocument document = new SVGDocument(stream, "."))
        {
            // Try to locate an existing <title> element
            Element titleElement = document.QuerySelector("title");

            if (titleElement == null)
            {
                // No <title> found – create one and add it to the root <svg>
                titleElement = (Element)document.CreateElementNS(SvgNamespace, "title");
                titleElement.InnerHTML = "Modified Title";
                document.RootElement.AppendChild(titleElement);
            }
            else
            {
                // Update the text of the existing <title> element
                titleElement.InnerHTML = "Modified Title";
            }

            // Save the modified SVG to the specified file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
