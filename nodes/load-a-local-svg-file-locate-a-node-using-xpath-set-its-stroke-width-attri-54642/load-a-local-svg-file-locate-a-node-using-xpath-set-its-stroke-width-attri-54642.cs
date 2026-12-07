// Task: Load a local SVG file, locate a node using XPath, set its stroke-width attribute, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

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
            // Locate the element with XPath – here we target the <rect> having id="rect1"
            IXPathResult xpathResult = document.Evaluate(
                "//rect[@id='rect1']",
                document,          // context node
                null,              // namespace resolver (none needed)
                XPathResultType.Any,
                null);             // result object (not used)

            // Get the first matching node
            Element targetElement = xpathResult.IterateNext() as Element;

            if (targetElement == null)
            {
                Console.WriteLine("Target element not found.");
                return;
            }

            // Set (or replace) the stroke-width attribute
            targetElement.SetAttribute("stroke-width", "5");

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
