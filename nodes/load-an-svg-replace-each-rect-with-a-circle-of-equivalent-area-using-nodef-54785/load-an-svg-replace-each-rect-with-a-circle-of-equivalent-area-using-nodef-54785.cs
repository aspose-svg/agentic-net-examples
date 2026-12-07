// Task: Load an SVG, replace each <rect> with a <circle> of equivalent area using NodeFilter, and save.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Filter that accepts only <rect> elements
    private class RectFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            return string.Equals("rect", node.NodeName, StringComparison.OrdinalIgnoreCase)
                ? FILTER_ACCEPT
                : FILTER_REJECT;
        }
    }

    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // First pass: collect all <rect> nodes
            var rects = new List<SVGRectElement>();
            using (INodeIterator iterator = document.CreateNodeIterator(
                document, NodeFilter.SHOW_ALL, new RectFilter()))
            {
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    if (node is SVGRectElement rect)
                    {
                        rects.Add(rect);
                    }
                }
            }

            // Second pass: replace each rectangle with an equivalent circle
            foreach (SVGRectElement rect in rects)
            {
                // Retrieve rectangle geometry
                float x = rect.X.BaseVal.Value;
                float y = rect.Y.BaseVal.Value;
                float width = rect.Width.BaseVal.Value;
                float height = rect.Height.BaseVal.Value;

                // Compute equivalent circle radius (area = πr²)
                double area = width * height;
                double radius = Math.Sqrt(area / Math.PI);

                // Compute circle centre
                float cx = x + width / 2f;
                float cy = y + height / 2f;

                // Create a new <circle> element
                SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
                circle.Cx.BaseVal.Value = cx;
                circle.Cy.BaseVal.Value = cy;
                circle.R.BaseVal.Value = (float)radius;

                // Preserve presentation attributes from the rectangle
                foreach (string attr in new[] { "fill", "stroke", "stroke-width", "class", "style" })
                {
                    string value = rect.GetAttribute(attr);
                    if (!string.IsNullOrEmpty(value))
                    {
                        circle.SetAttribute(attr, value);
                    }
                }

                // Insert the circle into the same parent as the rectangle
                Node parent = rect.ParentNode;
                if (parent != null)
                {
                    parent.AppendChild(circle);
                }

                // Remove the original rectangle
                rect.Remove();
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
