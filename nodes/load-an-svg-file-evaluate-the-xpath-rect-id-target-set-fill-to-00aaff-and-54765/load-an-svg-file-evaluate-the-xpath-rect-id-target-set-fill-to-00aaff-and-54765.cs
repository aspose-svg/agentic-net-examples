// Task: Load an SVG file, evaluate the XPath "//rect[@id='target']", set fill to #00AAFF, and save the
//       result; resolve the SVG namespace explicitly for XPath selection.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a minimal SVG containing a <rect id="target"> element.
        // -----------------------------------------------------------------
        const string svgNamespace = "http://www.w3.org/2000/svg";
        string sourceSvg = $@"
<svg xmlns=""{svgNamespace}"" width=""200"" height=""200"">
    <rect id=""target"" x=""10"" y=""10"" width=""100"" height=""50"" fill=""red"" />
</svg>";

        // Save the source SVG to a file named source.svg
        using (SVGDocument srcDoc = new SVGDocument(sourceSvg, "."))
        {
            srcDoc.Save("source.svg");
        }

        // -----------------------------------------------------------------
        // 2. Load the SVG, locate the rectangle via XPath, change its fill.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument("source.svg"))
        {
            // Resolve namespaces for the XPath expression.
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // Evaluate XPath with the resolver.
            IXPathResult result = document.Evaluate(
                "//rect[@id='target']",
                document,
                resolver,
                XPathResultType.Any,
                null);

            // Get the first matching node.
            Element targetRect = result.IterateNext() as Element;
            if (targetRect == null)
            {
                Console.WriteLine("Target rectangle not found.");
                return;
            }

            // Set the new fill colour.
            targetRect.SetAttribute("fill", "#00AAFF");

            // Save the modified SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
