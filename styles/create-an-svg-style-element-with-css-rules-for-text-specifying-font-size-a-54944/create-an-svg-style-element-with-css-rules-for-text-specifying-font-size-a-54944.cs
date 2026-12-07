// Task: Create an SVG style element with CSS rules for text specifying font-size and fill, add text using
//       those rules, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -------------------------------------------------
            // 1. Add a <style> element with CSS rules for text
            // -------------------------------------------------
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            // CSS rule: set font-size and fill for all <text> elements
            styleElement.TextContent = "text { font-size: 24px; fill: blue; }";
            svgRoot.AppendChild(styleElement);

            // -------------------------------------------------
            // 2. Add a <text> element that will use the CSS rule
            // -------------------------------------------------
            SVGTextElement textElement = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            // Position the text within the canvas
            textElement.SetAttribute("x", "20");
            textElement.SetAttribute("y", "40");
            // No inline style – the CSS rule from <style> will apply
            textElement.TextContent = "Hello, Aspose SVG!";
            svgRoot.AppendChild(textElement);

            // Save the SVG document to a file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
