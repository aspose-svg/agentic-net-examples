// Task: Load an SVG file, inspect style sources before making changes, and output a summary text file.

// Program.cs
using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputSvg = "input.svg";
        const string summaryPath = "summary.txt";

        using (SVGDocument document = new SVGDocument(inputSvg))
        {
            var sb = new StringBuilder();

            // -----------------------------------------------------------------
            // 1. Report CSS rules defined inside <style> elements
            // -----------------------------------------------------------------
            var styleElements = document.QuerySelectorAll("style");
            if (styleElements.Length > 0)
            {
                sb.AppendLine("=== <style> Elements ===");
                foreach (Element styleEl in styleElements)
                {
                    string styleContent = styleEl.TextContent?.Trim() ?? string.Empty;
                    sb.AppendLine("<style> content:");
                    sb.AppendLine(styleContent);
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("No <style> elements found.");
                sb.AppendLine();
            }

            // -----------------------------------------------------------------
            // 2. Inspect each element for inline style and presentation attributes
            // -----------------------------------------------------------------
            var allElements = document.QuerySelectorAll("*");
            string[] presentationAttrs = new[]
            {
                "fill", "stroke", "stroke-width", "stroke-dasharray",
                "font-size", "font-family", "opacity", "visibility", "display"
            };

            foreach (Element element in allElements)
            {
                // Identify element
                string elementId = string.Empty;
                if (element is SVGElement svgEl && !string.IsNullOrEmpty(svgEl.Id))
                    elementId = svgEl.Id;

                string nodeName = element.NodeName;
                sb.AppendLine($"Element: <{nodeName}> Id: {(string.IsNullOrEmpty(elementId) ? "(none)" : elementId)}");

                // Inline style attribute
                string inlineStyle = element.GetAttribute("style");
                if (!string.IsNullOrWhiteSpace(inlineStyle))
                {
                    sb.AppendLine("  Inline style attribute:");
                    sb.AppendLine($"    style=\"{inlineStyle}\"");
                }
                else
                {
                    sb.AppendLine("  No inline style attribute.");
                }

                // Presentation attributes
                bool hasPresentation = false;
                foreach (string attr in presentationAttrs)
                {
                    if (element.HasAttribute(attr))
                    {
                        if (!hasPresentation)
                        {
                            sb.AppendLine("  Presentation attributes:");
                            hasPresentation = true;
                        }
                        sb.AppendLine($"    {attr}=\"{element.GetAttribute(attr)}\"");
                    }
                }
                if (!hasPresentation)
                {
                    sb.AppendLine("  No presentation attributes.");
                }

                sb.AppendLine(); // blank line between elements
            }

            // Write summary file
            File.WriteAllText(summaryPath, sb.ToString());
        }

        Console.WriteLine($"Saved {summaryPath}");
    }
}
