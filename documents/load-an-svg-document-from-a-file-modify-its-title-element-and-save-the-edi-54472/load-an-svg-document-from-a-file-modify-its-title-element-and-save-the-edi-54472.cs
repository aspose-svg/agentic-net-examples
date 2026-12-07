// Task: Load an SVG document from a file, modify its title element, and save the edited SVG to disk.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Try to locate an existing <title> element
            Element titleElement = document.QuerySelector("title");

            if (titleElement != null)
            {
                // Modify the text of the existing title element
                titleElement.InnerHTML = "Edited SVG Title";
            }
            else
            {
                // No <title> found – create a new one and add it to the root <svg>
                Element newTitle = document.CreateElementNS(SvgNamespace, "title");
                newTitle.InnerHTML = "Edited SVG Title";

                // Append the new title element to the root <svg>
                document.RootElement.AppendChild(newTitle);
            }

            // Save the edited SVG document
            document.Save(outputFile);
        }

        Console.WriteLine("Saved " + outputFile);
    }
}
