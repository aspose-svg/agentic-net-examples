// Task: Load an SVG, remove all empty <g> groups using INodeIterator with a filter, and save.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

namespace RemoveEmptyGroups
{
    // Filter that accepts only empty <g> elements.
    class EmptyGroupFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            // Accept node if it is a <g> element with no children.
            if (string.Equals(node.NodeName, "g", StringComparison.OrdinalIgnoreCase))
            {
                return node.FirstChild == null ? FILTER_ACCEPT : FILTER_REJECT;
            }

            return FILTER_REJECT;
        }
    }

    class Program
    {
        static void Main()
        {
            // -----------------------------------------------------------------
            // 1. Create a small SVG file that contains empty and non‑empty <g> groups.
            // -----------------------------------------------------------------
            const string sourceFile = "source.svg";
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <!-- Empty group -->
  <g id=""empty1""></g>

  <!-- Non‑empty group -->
  <g id=""nonempty"">
    <rect id=""r1"" x=""10"" y=""10"" width=""50"" height=""50"" fill=""blue"" />
  </g>

  <!-- Another empty group -->
  <g id=""empty2""></g>

  <!-- Some other element -->
  <circle id=""c1"" cx=""150"" cy=""150"" r=""30"" fill=""red"" />
</svg>";
            File.WriteAllText(sourceFile, svgContent);

            // -----------------------------------------------------------------
            // 2. Load the SVG document.
            // -----------------------------------------------------------------
            using (SVGDocument document = new SVGDocument(sourceFile))
            {
                // -----------------------------------------------------------------
                // 3. Create a NodeIterator that uses the EmptyGroupFilter.
                // -----------------------------------------------------------------
                using (INodeIterator iterator = document.CreateNodeIterator(
                    document,                     // root node
                    NodeFilter.SHOW_ELEMENT,      // examine element nodes
                    new EmptyGroupFilter()))      // our custom filter
                {
                    Node node;
                    var toRemove = new List<Element>();

                    // -----------------------------------------------------------------
                    // 4. Collect empty <g> elements.
                    // -----------------------------------------------------------------
                    while ((node = iterator.NextNode()) != null)
                    {
                        if (node is Element element)
                        {
                            toRemove.Add(element);
                        }
                    }

                    // -----------------------------------------------------------------
                    // 5. Remove the collected empty groups.
                    // -----------------------------------------------------------------
                    foreach (var element in toRemove)
                    {
                        element.Remove();
                    }
                }

                // -----------------------------------------------------------------
                // 6. Save the cleaned SVG.
                // -----------------------------------------------------------------
                const string outputFile = "output.svg";
                document.Save(outputFile);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
