// Task: Load an SVG, iterate over all <text> nodes using a custom NodeFilter, convert their content to
//       uppercase, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

namespace SvgTextUppercase
{
    // Custom filter that accepts only <text> elements.
    class TextNodeFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            return string.Equals(node.NodeName, "text", StringComparison.OrdinalIgnoreCase)
                ? FILTER_ACCEPT
                : FILTER_REJECT;
        }
    }

    class Program
    {
        static void Main()
        {
            // Load the SVG file from the working directory.
            using (SVGDocument document = new SVGDocument("input.svg"))
            {
                // Create a node iterator that walks the whole document and applies the custom filter.
                using (INodeIterator iterator = document.CreateNodeIterator(
                    document,                     // root node for traversal
                    NodeFilter.SHOW_ALL,          // show all node types
                    new TextNodeFilter()))        // our filter that selects <text> nodes
                {
                    Node node;
                    // Iterate over all accepted nodes.
                    while ((node = iterator.NextNode()) != null)
                    {
                        // Cast to SVGTextElement to access its children.
                        if (node is SVGTextElement textElement)
                        {
                            // Upper‑case the text inside any <tspan> descendants.
                            var tspanNodes = textElement.QuerySelectorAll("tspan");
                            foreach (Node tspanNode in tspanNodes)
                            {
                                if (tspanNode is SVGTSpanElement tspan)
                                {
                                    string txt = tspan.TextContent;
                                    if (!string.IsNullOrEmpty(txt))
                                    {
                                        tspan.TextContent = txt.ToUpperInvariant();
                                    }
                                }
                            }

                            // Upper‑case direct text nodes (if any) without removing child elements.
                            foreach (Node child in textElement.ChildNodes)
                            {
                                // Text nodes have the name "#text".
                                if (child.NodeName == "#text")
                                {
                                    // The Node interface exposes the node value via the NodeValue property.
                                    // Assign the upper‑cased value back to the same node.
                                    string txt = child.NodeValue;
                                    if (!string.IsNullOrEmpty(txt))
                                    {
                                        child.NodeValue = txt.ToUpperInvariant();
                                    }
                                }
                            }
                        }
                    }
                }

                // Save the modified SVG.
                document.Save("output.svg");
            }

            Console.WriteLine("Saved output.svg");
        }
    }
}
