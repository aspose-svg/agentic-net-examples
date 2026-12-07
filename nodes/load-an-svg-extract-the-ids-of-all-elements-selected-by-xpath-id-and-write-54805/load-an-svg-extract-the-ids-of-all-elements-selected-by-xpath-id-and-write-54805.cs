// Task: Load an SVG, extract the IDs of all elements selected by XPath "//@id", and write them to a CSV
//       file; resolve the SVG namespace explicitly for XPath selection.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Path to the SVG file in the sandbox
        const string inputSvg = "input.svg";
        const string outputCsv = "ids.csv";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputSvg))
        {
            // Create a namespace resolver based on the document node
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // Evaluate XPath "//@id" – selects all id attributes
            IXPathResult result = document.Evaluate(
                "//@id",
                document,
                resolver,
                XPathResultType.Any,
                null);

            // Collect the attribute values (the IDs)
            var ids = new List<string>();
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                // The selected nodes are Attr objects; their value holds the ID string
                string id = node.NodeValue?.ToString();
                if (!string.IsNullOrEmpty(id))
                    ids.Add(id);
            }

            // Write the IDs to a CSV file (one per line, with a header)
            using (var writer = new StreamWriter(outputCsv))
            {
                writer.WriteLine("Id");
                foreach (string id in ids)
                {
                    writer.WriteLine(id);
                }
            }
        }

        Console.WriteLine($"Saved {outputCsv}");
    }
}
