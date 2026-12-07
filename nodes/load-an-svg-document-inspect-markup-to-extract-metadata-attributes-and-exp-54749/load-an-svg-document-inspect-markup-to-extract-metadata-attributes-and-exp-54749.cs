// Task: Load an SVG document, inspect markup to extract metadata attributes, and export them to a CSV file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    // Escape a CSV field according to RFC 4180
    static string EscapeCsv(string value)
    {
        if (value == null)
            return string.Empty;

        bool mustQuote = value.Contains("\"") || value.Contains(",") || value.Contains("\n") || value.Contains("\r");
        if (mustQuote)
        {
            value = value.Replace("\"", "\"\"");
            return $"\"{value}\"";
        }
        return value;
    }

    static void Main()
    {
        // Load the SVG document from the working directory
        const string inputFile = "input.svg";
        const string outputCsv = "metadata.csv";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select every element in the document
            NodeList allElements = document.QuerySelectorAll("*");

            using (var writer = new StreamWriter(outputCsv))
            {
                // CSV header
                writer.WriteLine("ElementTag,ElementId,AttributeName,AttributeValue");

                // Iterate over each element and write its attributes
                foreach (Element element in allElements)
                {
                    string tagName = element.TagName;
                    string elementId = element.Id ?? string.Empty;

                    foreach (string attrName in element.GetAttributeNames())
                    {
                        string attrValue = element.GetAttribute(attrName) ?? string.Empty;

                        writer.WriteLine($"{EscapeCsv(tagName)},{EscapeCsv(elementId)},{EscapeCsv(attrName)},{EscapeCsv(attrValue)}");
                    }
                }
            }
        }

        Console.WriteLine($"Saved {outputCsv}");
    }
}
