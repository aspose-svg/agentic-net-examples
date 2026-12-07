// Task: Load an SVG file, inspect inline style attributes to decide modification strategy, and save a CSV of
//       elements and styles.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string inputSvg = "input.svg";
        const string outputSvg = "modified.svg";
        const string csvPath = "styles.csv";

        using (SVGDocument document = new SVGDocument(inputSvg))
        {
            using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
            {
                csvWriter.WriteLine("Tag,Id,InlineStyle");

                NodeList allElements = document.DocumentElement.QuerySelectorAll("*");

                foreach (Element element in allElements)
                {
                    string tag = element.TagName;
                    string id = element.Id ?? string.Empty;
                    string style = element.HasAttribute("style") ? element.GetAttribute("style") : string.Empty;

                    csvWriter.WriteLine($"{Escape(tag)},{Escape(id)},{Escape(style)}");

                    // If an inline style exists, modify a single property while preserving the rest.
                    if (!string.IsNullOrEmpty(style) && element is SVGElement svgElement)
                    {
                        // Example modification: set fill to "none" (any property can be changed similarly).
                        svgElement.Style.SetProperty("fill", "none", string.Empty);
                    }
                }
            }

            document.Save(outputSvg);
        }

        Console.WriteLine($"Saved {outputSvg} and {csvPath}");
    }

    static string Escape(string field)
    {
        if (field.Contains("\"") || field.Contains(",") || field.Contains("\n"))
        {
            field = field.Replace("\"", "\"\"");
            return $"\"{field}\"";
        }
        return field;
    }
}
