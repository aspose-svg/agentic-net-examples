// Task: Add an !important declaration in a CSS rule to override inline styles, then save the SVG.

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

            // Create a <rect> element in the SVG namespace
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "160");
            rect.SetAttribute("height", "100");
            // Inline style that will be overridden by the !important rule
            rect.SetAttribute("style", "fill: red; stroke: black; stroke-width: 2;");

            // Append the rectangle to the SVG root
            root.AppendChild(rect);

            // Create a <style> element with a CSS rule that uses !important
            SVGStyleElement styleElement = (SVGStyleElement)document.CreateElementNS(SvgNamespace, "style");
            styleElement.TextContent = "rect { fill: blue !important; stroke: green; stroke-width: 4; }";

            // Append the style element to the SVG root
            root.AppendChild(styleElement);

            // Save the SVG document
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
