// Task: Load an SVG, iterate circle elements with a custom NodeFilter, multiply each r attribute by 1.5, and
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class CircleFilter : NodeFilter
{
    // Accept only <circle> elements
    public override short AcceptNode(Node node)
    {
        return string.Equals(node.NodeName, "circle", StringComparison.OrdinalIgnoreCase)
            ? FILTER_ACCEPT
            : FILTER_REJECT;
    }
}

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a node iterator that uses the custom CircleFilter
            using (INodeIterator iterator = document.CreateNodeIterator(
                document,                     // root node for traversal
                NodeFilter.SHOW_ALL,          // show all node types
                new CircleFilter()))          // our filter that accepts only circles
            {
                Node node;
                // Iterate over all accepted nodes
                while ((node = iterator.NextNode()) != null)
                {
                    // The filter guarantees the node is a circle, but cast safely
                    if (node is SVGCircleElement circle)
                    {
                        // Multiply the radius by 1.5
                        float currentR = circle.R.BaseVal.Value;
                        circle.R.BaseVal.Value = currentR * 1.5f;
                    }
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
