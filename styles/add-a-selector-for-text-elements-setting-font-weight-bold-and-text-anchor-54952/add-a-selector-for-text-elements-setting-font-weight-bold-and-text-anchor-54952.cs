// Task: Add a selector for text elements setting font-weight bold and text-anchor middle, then save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // Define a CSS selector that applies to all <text> elements
            SVGElement style = (SVGElement)document.CreateElementNS(SvgNamespace, "style");
            style.TextContent = "text { font-weight: bold; text-anchor: middle; }";
            svg.AppendChild(style);

            // Add a sample <text> element to demonstrate the selector
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.Style.FontSize = "2em";
            text.SetAttribute("x", "200");
            text.SetAttribute("y", "100");
            text.SetAttribute("fill", "black");
            text.TextContent = "Sample Text";
            svg.AppendChild(text);

            // Save the SVG document
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
