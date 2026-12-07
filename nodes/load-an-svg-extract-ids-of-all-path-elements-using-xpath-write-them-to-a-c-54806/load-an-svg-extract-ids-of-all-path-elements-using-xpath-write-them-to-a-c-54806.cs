// Task: Load an SVG, extract IDs of all <path> elements using XPath, write them to a CSV file; resolve the
//       SVG namespace explicitly for XPath selection.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        const string inputFile = "input.svg";
        const string outputFile = "paths.csv";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // XPath expression to select all <path> elements (with or without an id)
            const string xpath = "//path";

            // Create a namespace resolver based on the document node
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // Evaluate the XPath with explicit namespace resolution and snapshot result type
            IXPathResult result = document.Evaluate(
                xpath,
                document,
                resolver,
                XPathResultType.OrderedNodeSnapshot,
                null);

            // Write the extracted IDs to a CSV file
            using (var writer = new StreamWriter(outputFile))
            {
                for (int i = 0; i < result.SnapshotLength; i++)
                {
                    Node node = result.SnapshotItem(i);
                    if (node is Element element)
                    {
                        // Get the value of the "id" attribute (empty string if not present)
                        string id = element.GetAttribute("id");
                        writer.WriteLine(id);
                    }
                }
            }

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
