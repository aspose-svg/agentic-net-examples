// Task: Load an SVG, use INodeIterator with a NodeFilter to traverse child nodes, count them, and write
//       count to a file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

namespace SvgNodeCount
{
    // NodeFilter that accepts every node.
    public class AllNodeFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            return FILTER_ACCEPT;
        }
    }

    class Program
    {
        static void Main()
        {
            // Path to the SVG file to be inspected.
            const string inputFile = "input.svg";

            // Load the SVG document.
            using (SVGDocument document = new SVGDocument(inputFile))
            {
                // Create a node iterator that walks the whole document tree.
                using (INodeIterator iterator = document.CreateNodeIterator(
                    document,
                    NodeFilter.SHOW_ALL,
                    new AllNodeFilter()))
                {
                    int count = 0;
                    Node node;

                    // Iterate through all accepted nodes and count them.
                    while ((node = iterator.NextNode()) != null)
                    {
                        count++;
                    }

                    // Write the count to a text file.
                    const string outputFile = "nodecount.txt";
                    File.WriteAllText(outputFile, count.ToString());

                    Console.WriteLine($"Saved {outputFile} with count {count}");
                }
            }
        }
    }
}
