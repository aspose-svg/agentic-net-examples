// Task: Load an SVG, use a namespace-resolved XPath to select unfilled rectangles within groups, set stroke
//       to #333333, and save.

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
            // XPath selects <rect> elements inside any <g> that have no fill attribute or fill="none"
            const string xpath = "//g//rect[not(@fill) or @fill='none']";

            // Resolve namespaces for the XPath evaluation
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // Evaluate the XPath expression and obtain a snapshot of matching nodes
            IXPathResult result = document.Evaluate(
                xpath,
                document,
                resolver,
                XPathResultType.OrderedNodeSnapshot,
                null);

            // Update each matching rectangle
            for (int i = 0; i < result.SnapshotLength; i++)
            {
                Node node = result.SnapshotItem(i);
                if (node is SVGRectElement rect)
                {
                    rect.SetAttribute("stroke", "#333333");
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
