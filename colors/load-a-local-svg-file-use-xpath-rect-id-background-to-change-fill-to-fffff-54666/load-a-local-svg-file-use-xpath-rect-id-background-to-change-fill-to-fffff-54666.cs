// Task: Load a local SVG file, use XPath "//rect[@id='background']" to change fill to "#FFFFFF", and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Evaluate the XPath expression to find the <rect> with id="background"
            IXPathResult xpathResult = document.Evaluate(
                "//rect[@id='background']",
                document,               // context node
                null,                   // namespace resolver (none needed)
                XPathResultType.Any,    // result type
                null);                  // result object (unused)

            // Get the first matching element
            Element rectElement = xpathResult.IterateNext() as Element;
            if (rectElement == null)
                throw new InvalidOperationException("Rectangle with id='background' not found.");

            // Change its fill attribute to white
            rectElement.SetAttribute("fill", "#FFFFFF");

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
