// Task: Load an SVG, extract the OuterHTML of all <path> elements, write them to a separate SVG file; wrap
//       extracted content in a namespaced SVG root and copy required definitions so the output is a complete
//       SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "paths_extracted.svg";

        // Load the source SVG document
        using (SVGDocument srcDoc = new SVGDocument(inputFile))
        {
            SVGSVGElement srcRoot = srcDoc.RootElement;

            // Create a new empty SVG document for the result
            using (SVGDocument outDoc = new SVGDocument())
            {
                // Build a root <svg> element for the output document
                SVGSVGElement outRoot = new SVGSVGElementBuilder()
                    .Width(100).Height(100) // placeholder values; real values will be copied later
                    .Build(outDoc.RootElement);

                // Copy essential attributes from the source root
                string width = srcRoot.GetAttribute("width");
                string height = srcRoot.GetAttribute("height");
                string viewBox = srcRoot.GetAttribute("viewBox");
                if (!string.IsNullOrEmpty(width)) outRoot.SetAttribute("width", width);
                if (!string.IsNullOrEmpty(height)) outRoot.SetAttribute("height", height);
                if (!string.IsNullOrEmpty(viewBox)) outRoot.SetAttribute("viewBox", viewBox);
                outRoot.SetAttribute("xmlns", "http://www.w3.org/2000/svg");

                // Copy the <defs> section (if present) so that referenced resources are available
                Element srcDefs = srcRoot.QuerySelector("defs");
                if (srcDefs != null)
                {
                    const string SvgNamespace = "http://www.w3.org/2000/svg";
                    Element outDefs = (Element)outDoc.CreateElementNS(SvgNamespace, "defs");
                    outDefs.InnerHTML = srcDefs.InnerHTML;
                    outRoot.AppendChild(outDefs);
                }

                // Extract every <path> element and copy it into the new document
                foreach (Element srcPath in srcRoot.QuerySelectorAll("path"))
                {
                    Element clonedPath = (Element)srcPath.CloneNode(true);
                    outRoot.AppendChild(clonedPath);
                }

                // Save the resulting SVG document
                outDoc.Save(outputFile);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
