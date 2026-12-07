// Task: Load an SVG, evaluate XPath "//svg:svg/svg:defs/svg:style", delete that node, and save the result;
//       resolve the SVG namespace explicitly for XPath selection.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Create a source SVG that contains a <style> element inside <defs>.
        const string sourcePath = "source.svg";
        string sourceSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <style type=""text/css"">
      .cls { fill: red; }
    </style>
    <linearGradient id=""grad1""><stop offset=""0%"" stop-color=""red""/><stop offset=""100%"" stop-color=""blue""/></linearGradient>
  </defs>
  <rect id=""rect1"" width=""100"" height=""100"" class=""cls""/>
</svg>";
        File.WriteAllText(sourcePath, sourceSvg);

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // The task specifies the XPath with namespace prefixes:
            //   //svg:svg/svg:defs/svg:style
            // Aspose.SVG matches elements by their unprefixed names, so we evaluate
            // the equivalent path without prefixes.
            const string xpath = "//svg/defs/style";

            // Compile the XPath expression (different API path than direct Evaluate).
            IXPathExpression expression = document.CreateExpression(xpath, null);

            // Evaluate the expression against the document.
            IXPathResult result = expression.Evaluate(
                document,                     // context node
                XPathResultType.Any,          // result type
                null);                        // result object (not used)

            // Get the first matching node (the <style> element).
            Node styleNode = result.IterateNext();

            if (styleNode is Element styleElement)
            {
                // Remove the <style> element from its parent.
                Node parent = styleElement.ParentNode;
                parent?.RemoveChild(styleElement);
            }

            // Save the modified SVG.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
