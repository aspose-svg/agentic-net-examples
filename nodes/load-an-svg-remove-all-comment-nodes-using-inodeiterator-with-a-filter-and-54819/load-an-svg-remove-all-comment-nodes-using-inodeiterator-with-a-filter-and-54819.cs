// Task: Load an SVG, remove all comment nodes using INodeIterator with a filter, and save the cleaned SVG.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Filter that accepts only comment nodes.
    private class CommentFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            // All nodes passed to this filter are comment nodes (because of SHOW_COMMENT),
            // so accept them.
            return FILTER_ACCEPT;
        }
    }

    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a simple SVG file that contains comment nodes.
        // -----------------------------------------------------------------
        const string sourcePath = "source.svg";
        string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
  <rect id='r1' width='50' height='50' fill='red' />
  <!-- This is a comment that should be removed -->
  <circle cx='100' cy='50' r='30' fill='green' />
  <!-- Another comment to delete -->
</svg>";
        File.WriteAllText(sourcePath, svgContent);

        // -----------------------------------------------------------------
        // 2. Load the SVG document.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // -----------------------------------------------------------------
            // 3. Create a NodeIterator that iterates over comment nodes only.
            // -----------------------------------------------------------------
            using (INodeIterator iterator = document.CreateNodeIterator(
                       document,                     // root node
                       NodeFilter.SHOW_COMMENT,      // show only comment nodes
                       new CommentFilter()))         // filter that accepts them
            {
                var comments = new List<Node>();
                Node commentNode;

                // Collect comment nodes first.
                while ((commentNode = iterator.NextNode()) != null)
                {
                    comments.Add(commentNode);
                }

                // -----------------------------------------------------------------
                // 4. Remove each collected comment node from its parent.
                // -----------------------------------------------------------------
                foreach (var node in comments)
                {
                    node.ParentNode?.RemoveChild(node);
                }
            }

            // -----------------------------------------------------------------
            // 5. Save the cleaned SVG.
            // -----------------------------------------------------------------
            const string cleanedPath = "cleaned.svg";
            document.Save(cleanedPath);
            Console.WriteLine($"Saved {cleanedPath}");
        }
    }
}
