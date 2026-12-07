// Task: Load an SVG, use a custom NodeFilter to iterate <path> nodes, collect IDs, and write them to a text
//       file.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Custom filter that accepts only <path> elements.
    private class PathFilter : NodeFilter
    {
        public override short AcceptNode(Node n)
        {
            // NodeName for a <path> element is "path".
            return string.Equals("path", n.NodeName, StringComparison.OrdinalIgnoreCase)
                ? FILTER_ACCEPT
                : FILTER_REJECT;
        }
    }

    static void Main()
    {
        // Load the SVG file (assumed to be in the working directory).
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            var pathIds = new List<string>();

            // Create a node iterator that walks the whole document and applies the PathFilter.
            using (INodeIterator iterator = document.CreateNodeIterator(
                document,                     // root node for traversal
                NodeFilter.SHOW_ALL,          // show all node types
                new PathFilter()))           // our custom filter
            {
                Node node;
                // Iterate over all accepted nodes.
                while ((node = iterator.NextNode()) != null)
                {
                    // The accepted nodes are Elements; retrieve their "id" attribute.
                    if (node is Element element)
                    {
                        string id = element.GetAttribute("id");
                        if (!string.IsNullOrEmpty(id))
                        {
                            pathIds.Add(id);
                        }
                    }
                }
            }

            // Write the collected IDs to a text file.
            const string outputFile = "path_ids.txt";
            File.WriteAllLines(outputFile, pathIds);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
