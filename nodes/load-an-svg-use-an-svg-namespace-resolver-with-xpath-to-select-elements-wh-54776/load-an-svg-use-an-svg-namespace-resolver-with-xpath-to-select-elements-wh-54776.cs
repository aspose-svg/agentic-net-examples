// Task: Load an SVG, use an SVG namespace resolver with XPath to select elements whose stroke is black,
//       change their stroke to blue, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // XPath expression that selects any element with stroke="black"
            const string xpath = "//*[@stroke='black']";

            // Create a namespace resolver based on the document (required by Evaluate)
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // Evaluate the XPath, requesting an ordered node snapshot result
            IXPathResult result = document.Evaluate(
                xpath,
                document.DocumentElement,   // context node
                resolver,
                XPathResultType.OrderedNodeSnapshot,
                null);

            // Iterate over the selected nodes and change their stroke to blue
            for (int i = 0; i < result.SnapshotLength; i++)
            {
                Node node = result.SnapshotItem(i);
                if (node is Element element)
                {
                    element.SetAttribute("stroke", "blue");
                }
            }

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
