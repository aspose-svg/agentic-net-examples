// Task: Define a CSS rule for links, then apply an inline style changing fill, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument())
        {
            SVGSVGElement svgRoot = document.RootElement;

            // 1. Define a CSS rule for links (<a> elements)
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            styleElement.AppendChild(document.CreateTextNode("a { fill: green; }"));
            svgRoot.AppendChild(styleElement);

            // 2. Create a link element and apply an inline style
            Element linkElement = document.CreateElementNS(SvgNamespace, "a");
            linkElement.SetAttribute("href", "#");
            linkElement.SetAttribute("style", "fill: red; stroke: black");

            // Add a simple rectangle inside the link so the style is visible
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "120");
            rect.SetAttribute("height", "80");
            linkElement.AppendChild(rect);

            // Append the link (with its child rectangle) to the SVG root
            svgRoot.AppendChild(linkElement);

            // 3. Save the SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
