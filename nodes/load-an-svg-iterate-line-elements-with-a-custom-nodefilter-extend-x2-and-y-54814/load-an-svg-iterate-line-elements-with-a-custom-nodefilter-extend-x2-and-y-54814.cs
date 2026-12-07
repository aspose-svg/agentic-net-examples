// Task: Load an SVG, iterate line elements with a custom NodeFilter, extend x2 and y2 to double each line's
//       length about x1 and y1, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Custom filter that accepts only <line> elements
    private class LineFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            return string.Equals("line", node.NodeName, StringComparison.OrdinalIgnoreCase)
                ? FILTER_ACCEPT
                : FILTER_REJECT;
        }
    }

    static void Main()
    {
        // Load the SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a node iterator that walks all nodes but returns only lines
            using (INodeIterator iterator = document.CreateNodeIterator(
                document,
                NodeFilter.SHOW_ALL,
                new LineFilter()))
            {
                Node node;
                // Iterate over accepted nodes
                while ((node = iterator.NextNode()) != null)
                {
                    // Cast to SVGLineElement (safe because filter only accepts lines)
                    SVGLineElement line = node as SVGLineElement;
                    if (line == null) continue;

                    // Read original coordinates
                    double x1 = line.X1.BaseVal.Value;
                    double y1 = line.Y1.BaseVal.Value;
                    double x2 = line.X2.BaseVal.Value;
                    double y2 = line.Y2.BaseVal.Value;

                    // Double the length about (x1, y1)
                    double newX2 = 2 * x2 - x1;
                    double newY2 = 2 * y2 - y1;

                    // Update the line's end point
                    line.X2.BaseVal.Value = (float)newX2;
                    line.Y2.BaseVal.Value = (float)newY2;
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
