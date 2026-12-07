// Task: Load an SVG, extract a list of element tag names using NodeFilter, and write them to a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Custom filter that accepts only element nodes.
    private class ElementNodeFilter : NodeFilter
    {
        public override short AcceptNode(Node n)
        {
            return n.NodeType == Node.ELEMENT_NODE ? FILTER_ACCEPT : FILTER_SKIP;
        }
    }

    static void Main()
    {
        // Load the SVG file from the current working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            var tagNames = new List<string>();

            // Create a node iterator that walks the whole tree and applies the filter.
            using (INodeIterator iterator = document.CreateNodeIterator(
                document,
                NodeFilter.SHOW_ALL,
                new ElementNodeFilter()))
            {
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    if (node is Element element)
                    {
                        tagNames.Add(element.TagName);
                    }
                }
            }

            // Serialize the list of tag names to JSON without using System.Text.Json.
            string json = "[" + string.Join(",", tagNames.Select(t => $"\"{t}\"")) + "]";

            File.WriteAllText("tags.json", json);
            Console.WriteLine("Saved tags.json");
        }
    }
}
