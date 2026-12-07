// Task: Load a local SVG, replace the first desc text with "Updated illustration" using INodeIterator, and
//       save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a node iterator that walks through all nodes in the document
            using (INodeIterator iterator = document.CreateNodeIterator(document, NodeFilter.SHOW_ALL))
            {
                Node node;
                // Iterate until the first <desc> element is found
                while ((node = iterator.NextNode()) != null)
                {
                    // Check if the current node is a <desc> element
                    if (string.Equals(node.NodeName, "desc", StringComparison.OrdinalIgnoreCase))
                    {
                        // Cast to Element to modify its text content
                        if (node is Element descElement)
                        {
                            descElement.TextContent = "Updated illustration";
                            break; // Only replace the first <desc>
                        }
                    }
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
