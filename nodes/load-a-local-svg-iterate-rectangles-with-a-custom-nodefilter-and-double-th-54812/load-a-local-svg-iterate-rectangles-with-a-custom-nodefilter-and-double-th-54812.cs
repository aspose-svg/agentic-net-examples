// Task: Load a local SVG, iterate rectangles with a custom NodeFilter and double their width and height, and
//       save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

namespace SvgRectDoubler
{
    // Custom filter that accepts only <rect> elements.
    public class RectFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            return string.Equals("rect", node.NodeName, StringComparison.OrdinalIgnoreCase)
                ? FILTER_ACCEPT
                : FILTER_REJECT;
        }
    }

    class Program
    {
        static void Main()
        {
            // Load the SVG file from the current working directory.
            using (SVGDocument document = new SVGDocument("input.svg"))
            {
                // Create a node iterator that walks all nodes but returns only rectangles.
                using (INodeIterator iterator = document.CreateNodeIterator(
                    document,
                    NodeFilter.SHOW_ALL,
                    new RectFilter()))
                {
                    Node node;
                    // Iterate over accepted nodes.
                    while ((node = iterator.NextNode()) != null)
                    {
                        // Cast the node to SVGRectElement to access geometry properties.
                        if (node is SVGRectElement rect)
                        {
                            // Double width and height.
                            rect.Width.BaseVal.Value *= 2;
                            rect.Height.BaseVal.Value *= 2;
                        }
                    }
                }

                // Save the modified SVG.
                string outputPath = "output.svg";
                document.Save(outputPath);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
