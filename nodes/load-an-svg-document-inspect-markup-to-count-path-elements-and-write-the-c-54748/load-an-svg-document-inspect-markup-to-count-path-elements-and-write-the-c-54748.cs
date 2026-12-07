// Task: Load an SVG document, inspect markup to count path elements, and write the count into a JSON file.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";

        // Output JSON file
        const string outputFile = "path-count.json";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Retrieve all <path> elements in the document
            // GetElementsByTagName returns a NodeList; its Length property gives the count
            var pathElements = document.GetElementsByTagName("path");
            int count = pathElements.Length;

            // Serialize the count to JSON
            string json = JsonSerializer.Serialize(new { pathCount = count }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputFile, json);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
