// Task: Load an SVG, replace each <circle> with a <rect> of equivalent bounding box using NodeFilter, and
//       save.

using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Collect all circles using a NodeIterator (NodeFilter is used via SHOW_ALL)
            List<SVGCircleElement> circles = new List<SVGCircleElement>();
            using (INodeIterator iterator = document.CreateNodeIterator(document, NodeFilter.SHOW_ALL, null))
            {
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    if (node is SVGCircleElement circle)
                    {
                        circles.Add(circle);
                    }
                }
            }

            // Replace each collected circle with an equivalent rectangle
            foreach (SVGCircleElement circle in circles)
            {
                float cx = circle.Cx.BaseVal.Value;
                float cy = circle.Cy.BaseVal.Value;
                float r = circle.R.BaseVal.Value;

                SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
                rect.X.BaseVal.Value = cx - r;
                rect.Y.BaseVal.Value = cy - r;
                rect.Width.BaseVal.Value = 2 * r;
                rect.Height.BaseVal.Value = 2 * r;

                // Copy presentation attributes from the circle to the rectangle
                string fill = circle.GetAttribute("fill");
                if (!string.IsNullOrEmpty(fill)) rect.SetAttribute("fill", fill);

                string stroke = circle.GetAttribute("stroke");
                if (!string.IsNullOrEmpty(stroke)) rect.SetAttribute("stroke", stroke);

                string classAttr = circle.GetAttribute("class");
                if (!string.IsNullOrEmpty(classAttr)) rect.SetAttribute("class", classAttr);

                string style = circle.GetAttribute("style");
                if (!string.IsNullOrEmpty(style)) rect.SetAttribute("style", style);

                // Insert the rectangle and remove the original circle
                Node parent = circle.ParentNode;
                parent?.AppendChild(rect);
                circle.Remove();
            }

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
