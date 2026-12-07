// Task: Load an SVG, read the InnerHTML of a <defs> element, and export it to a separate SVG fragment file;
//       wrap extracted content in a namespaced SVG root and copy required definitions so the output is a
//       complete SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the source SVG file that contains a <defs> element.
        const string inputFile = "input.svg";
        using (var sourceDoc = new SVGDocument(inputFile))
        {
            // Locate the first <defs> element in the document.
            Element defsElement = sourceDoc.QuerySelector("defs");
            if (defsElement == null)
                throw new InvalidOperationException("No <defs> element found in the source SVG.");

            // Extract the inner markup of the <defs> element.
            string defsInnerHtml = defsElement.InnerHTML;

            // Create a new empty SVG document for the fragment.
            using (var fragmentDoc = new SVGDocument())
            {
                // Use the existing root <svg> element of the empty document.
                Element svgRoot = fragmentDoc.RootElement;

                // Optionally copy width/height from the source root.
                string width = sourceDoc.RootElement.GetAttribute("width");
                string height = sourceDoc.RootElement.GetAttribute("height");
                if (!string.IsNullOrEmpty(width)) svgRoot.SetAttribute("width", width);
                if (!string.IsNullOrEmpty(height)) svgRoot.SetAttribute("height", height);

                // Create a <defs> element, fill it with the extracted markup, and attach it.
                const string svgNs = "http://www.w3.org/2000/svg";
                Element newDefs = fragmentDoc.CreateElementNS(svgNs, "defs");
                newDefs.InnerHTML = defsInnerHtml;
                svgRoot.AppendChild(newDefs);

                // Save the fragment as a complete SVG document.
                const string outputFile = "defs_fragment.svg";
                fragmentDoc.Save(outputFile);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
