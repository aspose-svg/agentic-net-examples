// Task: Load an SVG, read the InnerHTML of the first <svg> element, and store it in a SVG snippet file; wrap
//       extracted content in a namespaced SVG root and copy required definitions so the output is a complete
//       SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output snippet file (complete SVG document)
        const string outputFile = "snippet.svg";

        // Load the source SVG document
        using (SVGDocument sourceDoc = new SVGDocument(inputFile))
        {
            // The first <svg> element is the document element (root)
            Element sourceRoot = sourceDoc.DocumentElement;

            // Extract the inner markup (children of the root element)
            string innerMarkup = sourceRoot.InnerHTML;

            // Preserve width and height attributes if they exist
            string width = sourceRoot.GetAttribute("width");
            string height = sourceRoot.GetAttribute("height");

            // Build a new SVG document string that wraps the extracted content
            string svgHeader = "<svg xmlns=\"http://www.w3.org/2000/svg\"";
            if (!string.IsNullOrEmpty(width))
                svgHeader += $" width=\"{width}\"";
            if (!string.IsNullOrEmpty(height))
                svgHeader += $" height=\"{height}\"";
            svgHeader += ">";

            string newSvgContent = svgHeader + innerMarkup + "</svg>";

            // Create a new SVGDocument from the constructed markup
            using (SVGDocument snippetDoc = new SVGDocument(newSvgContent, "."))
            {
                // Save the complete SVG snippet
                snippetDoc.Save(outputFile);
            }
        }

        Console.WriteLine("Saved snippet.svg");
    }
}
