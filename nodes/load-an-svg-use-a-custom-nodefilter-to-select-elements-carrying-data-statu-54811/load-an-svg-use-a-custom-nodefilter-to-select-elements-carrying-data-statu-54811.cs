// Task: Load an SVG, use a custom NodeFilter to select elements carrying data-status, toggle its value
//       between active and inactive, and save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Custom filter that accepts only elements having a "data-status" attribute
    private class StatusFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            if (node is Element element && element.HasAttribute("data-status"))
                return FILTER_ACCEPT;
            return FILTER_REJECT;
        }
    }

    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a small SVG file (source.svg) with some elements that
        //    have a data-status attribute and some that do not.
        // -----------------------------------------------------------------
        const string sourceFile = "source.svg";
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" x=""10"" y=""10"" width=""50"" height=""50"" fill=""red"" data-status=""active""/>
  <circle id=""c1"" cx=""100"" cy=""50"" r=""30"" fill=""green""/>
  <ellipse id=""e1"" cx=""150"" cy=""150"" rx=""20"" ry=""10"" fill=""blue"" data-status=""inactive""/>
  <g id=""g1"" data-status=""active"">
    <line x1=""0"" y1=""0"" x2=""200"" y2=""200"" stroke=""black""/>
  </g>
</svg>";
        File.WriteAllText(sourceFile, svgContent);

        // -----------------------------------------------------------------
        // 2. Load the SVG document.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // -----------------------------------------------------------------
            // 3. Create a NodeIterator with the custom StatusFilter.
            // -----------------------------------------------------------------
            using (INodeIterator iterator = document.CreateNodeIterator(
                       document,               // start node (the document itself)
                       NodeFilter.SHOW_ALL,   // examine all node types
                       new StatusFilter()))   // our filter
            {
                Node node;
                // -----------------------------------------------------------------
                // 4. Iterate over accepted nodes and toggle the data-status value.
                // -----------------------------------------------------------------
                while ((node = iterator.NextNode()) != null)
                {
                    // The filter guarantees the node is an Element with the attribute.
                    Element element = (Element)node;
                    string current = element.GetAttribute("data-status");
                    string newValue = string.Equals(current, "active", StringComparison.OrdinalIgnoreCase)
                                      ? "inactive"
                                      : "active";
                    element.SetAttribute("data-status", newValue);
                }
            }

            // -----------------------------------------------------------------
            // 5. Save the modified SVG.
            // -----------------------------------------------------------------
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
