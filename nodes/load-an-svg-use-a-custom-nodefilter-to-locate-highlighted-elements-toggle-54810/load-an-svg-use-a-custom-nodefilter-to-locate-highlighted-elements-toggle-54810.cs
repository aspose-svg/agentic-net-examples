// Task: Load an SVG, use a custom NodeFilter to locate highlighted elements, toggle opacity between 0.5 and
//       1, and save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Custom filter that accepts nodes whose id or class attribute equals "highlight"
    private class HighlightFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            // Only element nodes can have attributes
            if (node is Element element)
            {
                // Check id attribute
                string id = element.GetAttribute("id");
                if (string.Equals(id, "highlight", StringComparison.OrdinalIgnoreCase))
                    return FILTER_ACCEPT;

                // Check class attribute (may contain multiple classes)
                string classAttr = element.GetAttribute("class");
                if (!string.IsNullOrEmpty(classAttr))
                {
                    var classes = classAttr.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var cls in classes)
                    {
                        if (string.Equals(cls, "highlight", StringComparison.OrdinalIgnoreCase))
                            return FILTER_ACCEPT;
                    }
                }
            }
            return FILTER_REJECT;
        }
    }

    static void Main()
    {
        // Ensure a fallback source SVG exists (used only if the target file lacks highlighted elements)
        const string fallbackPath = "source.svg";
        if (!File.Exists(fallbackPath))
        {
            string fallbackSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" width=""50"" height=""50"" fill=""red""/>
  <circle id=""c1"" class=""highlight"" cx=""100"" cy=""100"" r=""30"" fill=""blue""/>
  <ellipse cx=""150"" cy=""50"" rx=""20"" ry=""10"" fill=""green""/>
</svg>";
            File.WriteAllText(fallbackPath, fallbackSvg);
        }

        // Choose the SVG to process: text.svg (contains a highlighted element) or fallback source.svg
        string inputPath = "text.svg";
        if (!File.Exists(inputPath))
            inputPath = fallbackPath;

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create a node iterator that uses the custom HighlightFilter
            using (INodeIterator iterator = document.CreateNodeIterator(
                document,
                NodeFilter.SHOW_ALL,
                new HighlightFilter()))
            {
                Node node;
                // Iterate over all accepted nodes
                while ((node = iterator.NextNode()) != null)
                {
                    if (node is Element element)
                    {
                        // Toggle opacity between 0.5 and 1
                        string currentOpacity = element.GetAttribute("opacity");
                        if (string.IsNullOrEmpty(currentOpacity) || currentOpacity == "1")
                            element.SetAttribute("opacity", "0.5");
                        else
                            element.SetAttribute("opacity", "1");
                    }
                }
            }

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
