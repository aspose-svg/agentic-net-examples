// Task: Load an SVG, use an SVG namespace resolver with XPath to locate item, add the class highlight, and
//       save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Create a namespace resolver based on the document node
            IXPathNSResolver resolver = document.CreateNSResolver(document);

            // XPath expression to locate the element to modify (example: element with id="rect1")
            const string xpath = "//*[@id='rect1']";

            // Evaluate the XPath expression
            IXPathResult result = document.Evaluate(
                xpath,
                document,
                resolver,
                XPathResultType.Any,
                null);

            // Get the first matching element
            Element element = result.IterateNext() as Element;

            if (element == null)
            {
                Console.WriteLine("Element not found.");
                return;
            }

            // Add the class "highlight" to the element's existing class list
            string existingClass = element.GetAttribute("class");
            string newClass = string.IsNullOrWhiteSpace(existingClass)
                ? "highlight"
                : existingClass + " highlight";
            element.SetAttribute("class", newClass);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
