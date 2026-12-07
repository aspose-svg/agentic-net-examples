// Task: Load an SVG, update color declarations in the TextContent of its style element, and save SVG.

using System;
using System.Text.RegularExpressions;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        const string newColor = "#1976d2";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Update every <style> element in the SVG
            foreach (Element styleElement in document.QuerySelectorAll("style"))
            {
                string css = styleElement.TextContent ?? string.Empty;

                // Replace any stroke color declaration
                css = Regex.Replace(
                    css,
                    @"(?<=stroke:\s*)([^;]+)",
                    newColor,
                    RegexOptions.IgnoreCase);

                // Replace any fill color declaration
                css = Regex.Replace(
                    css,
                    @"(?<=fill:\s*)([^;]+)",
                    newColor,
                    RegexOptions.IgnoreCase);

                styleElement.TextContent = css;
            }

            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
