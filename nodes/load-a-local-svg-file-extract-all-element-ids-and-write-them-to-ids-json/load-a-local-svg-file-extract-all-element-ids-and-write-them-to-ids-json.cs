// Task: Load a local SVG file, extract all element IDs and write them to ids.json.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the SVG file to process (must exist in the working directory)
        const string svgPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Select all elements in the document
            var allElements = document.QuerySelectorAll("*");

            // Collect the values of the "id" attribute
            var ids = new List<string>();
            foreach (Element element in allElements)
            {
                string id = element.GetAttribute("id");
                if (!string.IsNullOrEmpty(id))
                {
                    ids.Add(id);
                }
            }

            // Serialize the list of IDs to JSON (indented for readability)
            string json = JsonSerializer.Serialize(ids, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            const string outputPath = "ids.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine("Saved ids.json");
        }
    }
}
