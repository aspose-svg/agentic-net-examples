// Task: Load a local SVG file, use XPath to remove all comment nodes, and save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        const string sourceFile = "source.svg";
        const string outputFile = "cleaned.svg";

        // If the source SVG with comments does not exist, create it.
        if (!File.Exists(sourceFile))
        {
            string svgWithComment = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <!-- Sample comment that will be removed -->
  <rect x='10' y='10' width='50' height='50' fill='red' />
</svg>";

            // Load the markup into a document and save it.
            using (SVGDocument doc = new SVGDocument(svgWithComment, "."))
            {
                doc.Save(sourceFile);
            }

            Console.WriteLine($"Created {sourceFile}");
        }

        // Load the SVG that contains comment nodes.
        using (SVGDocument doc = new SVGDocument(sourceFile))
        {
            // Evaluate XPath to select all comment nodes using a snapshot result.
            IXPathResult result = doc.Evaluate(
                "//comment()",
                doc,
                null,
                Aspose.Svg.Dom.XPath.XPathResultType.OrderedNodeSnapshot,
                null);

            // Remove each comment node from its parent.
            for (int i = 0; i < result.SnapshotLength; i++)
            {
                Node commentNode = result.SnapshotItem(i);
                Node parent = commentNode.ParentNode;
                if (parent != null)
                {
                    parent.RemoveChild(commentNode);
                }
            }

            // Save the cleaned SVG.
            doc.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
