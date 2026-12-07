// Task: Add multiple text elements with consistent styling using a global CSS block, then save SVG.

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
            // Access the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // Add a global <style> block with a CSS class for text styling
            // ------------------------------------------------------------
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            // CSS rule: class .myText defines fill color and font size
            styleElement.TextContent = ".myText { fill: darkblue; font-size: 24px; font-family: Arial; }";
            svgRoot.AppendChild(styleElement);

            // ------------------------------------------------------------
            // Add multiple <text> elements that use the .myText class
            // ------------------------------------------------------------
            string[] messages = { "First line", "Second line", "Third line" };
            int startY = 40;
            int stepY = 30;

            for (int i = 0; i < messages.Length; i++)
            {
                // Create a <text> element
                Element textElement = document.CreateElementNS(SvgNamespace, "text");
                // Assign the CSS class defined above
                textElement.SetAttribute("class", "myText");
                // Position the text
                textElement.SetAttribute("x", "20");
                textElement.SetAttribute("y", (startY + i * stepY).ToString());
                // Set the displayed text
                textElement.TextContent = messages[i];

                // Append the text element to the root <svg>
                svgRoot.AppendChild(textElement);
            }

            // Save the resulting SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
