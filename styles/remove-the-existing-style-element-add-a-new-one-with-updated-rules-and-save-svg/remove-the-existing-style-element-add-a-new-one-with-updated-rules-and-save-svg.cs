// Task: Remove the existing style element, add a new one with updated rules, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // 1. Remove the existing <style> element (if any)
            Element existingStyle = document.QuerySelector("style");
            if (existingStyle != null && existingStyle.ParentNode != null)
            {
                existingStyle.ParentNode.RemoveChild(existingStyle);
            }

            // 2. Create a new <style> element with updated CSS rules
            Element newStyle = document.CreateElementNS(SvgNamespace, "style");

            string cssRules = @"
                .shape { fill: #ff6600; stroke: #222222; stroke-width: 2; }
                text { font-family: Arial, Helvetica, sans-serif; font-size: 16px; fill: #333333; }
            ";

            newStyle.TextContent = cssRules.Trim();

            // Append the new <style> element to the root <svg> element
            document.RootElement.AppendChild(newStyle);

            // 3. Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
