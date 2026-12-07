// Task: Add a selector for paths setting fill-rule evenodd and clip-rule nonzero, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a <style> element that defines a selector for all <path> elements
            // and sets the required fill-rule and clip-rule values.
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            styleElement.SetAttribute("type", "text/css");
            string cssRule = "path { fill-rule: evenodd; clip-rule: nonzero; }";
            styleElement.AppendChild(document.CreateTextNode(cssRule));

            // Append the <style> element to the root <svg>
            root.AppendChild(styleElement);

            // Add a simple <path> element so the document is not empty
            SVGPathElement pathElement = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            pathElement.SetAttribute("d", "M10 10 H 90 V 90 H 10 Z");
            pathElement.SetAttribute("stroke", "black");
            pathElement.SetAttribute("fill", "none");

            // Append the <path> element to the root <svg>
            root.AppendChild(pathElement);

            // Save the resulting SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
