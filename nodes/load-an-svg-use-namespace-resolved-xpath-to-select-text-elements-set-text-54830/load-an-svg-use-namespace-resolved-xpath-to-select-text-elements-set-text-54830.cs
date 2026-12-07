// Task: Load an SVG, use namespace-resolved XPath to select text elements, set text-anchor to middle, and
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a namespace resolver for the SVG document
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // Evaluate XPath that selects all <text> elements (no namespace prefix)
            IXPathResult result = document.Evaluate(
                "//text",
                document,
                resolver,
                XPathResultType.OrderedNodeSnapshot,
                null);

            // Modify each selected text element
            for (int i = 0; i < result.SnapshotLength; i++)
            {
                Node node = result.SnapshotItem(i);
                if (node is SVGTextElement textElement)
                {
                    textElement.SetAttribute("text-anchor", "middle");
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
