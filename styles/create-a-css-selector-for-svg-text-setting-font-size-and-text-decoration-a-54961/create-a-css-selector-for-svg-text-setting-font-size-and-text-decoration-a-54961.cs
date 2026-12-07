// Task: Create a CSS selector for SVG text setting font-size and text-decoration, apply it to visible text,
//       and save SVG.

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

            // ------------------------------------------------------------
            // 1. Add a <style> element with a CSS rule for text elements
            // ------------------------------------------------------------
            // Create <style> element
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            // Define a class selector that sets font-size and text-decoration
            styleElement.InnerHTML = ".myText { font-size: 24px; text-decoration: underline; }";
            // Append the style element to the root
            svgRoot.AppendChild(styleElement);

            // ------------------------------------------------------------
            // 2. Add a visible <text> element that uses the CSS class
            // ------------------------------------------------------------
            // Create <text> element
            Element textElement = document.CreateElementNS(SvgNamespace, "text");
            // Position the text
            textElement.SetAttribute("x", "50");
            textElement.SetAttribute("y", "80");
            // Assign the CSS class defined above
            textElement.SetAttribute("class", "myText");
            // Set the displayed text
            textElement.TextContent = "Hello, SVG!";
            // Append the text element to the root
            svgRoot.AppendChild(textElement);

            // ------------------------------------------------------------
            // 3. Save the SVG document
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
