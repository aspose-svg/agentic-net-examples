// Task: Load an SVG, use a namespace-resolved XPath to select rectangles with class highlight, increase each
//       width by 10%, and save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Create a simple SVG that contains rectangles, some with class="highlight"
        const string sourceFile = "source.svg";
        string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect id='r1' x='10' y='10' width='50' height='30' class='highlight' fill='red'/>
  <rect id='r2' x='70' y='10' width='50' height='30' fill='blue'/>
  <rect id='r3' x='10' y='50' width='80' height='40' class='highlight' fill='green'/>
</svg>";
        File.WriteAllText(sourceFile, svgContent);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // XPath that selects <rect> elements whose class attribute contains "highlight"
            string xpath = "//rect[contains(concat(' ', normalize-space(@class), ' '), ' highlight ')]";

            // Create a namespace resolver (required even though we use unprefixed names)
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // Evaluate the XPath expression using a snapshot result to allow safe modification
            IXPathResult result = document.Evaluate(
                xpath,
                document,
                resolver,
                XPathResultType.OrderedNodeSnapshot,
                null);

            // Iterate over the snapshot and increase each rectangle's width by 10%
            for (int i = 0; i < result.SnapshotLength; i++)
            {
                Node node = result.SnapshotItem(i);
                if (node is SVGRectElement rect)
                {
                    float oldWidth = rect.Width.BaseVal.Value;
                    rect.Width.BaseVal.Value = oldWidth * 1.1f;
                }
            }

            // Save the modified SVG
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
