// Task: Load an SVG, read the OuterHTML of a <path> element, and store it in a JSON file.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the SVG file that contains at least one <path> element.
        const string svgPath = "input.svg";

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Find the first <path> element in the document.
            Element pathElement = document.QuerySelector("path");
            if (pathElement == null)
            {
                Console.WriteLine("No <path> element was found in the SVG.");
                return;
            }

            // Get the markup of the element, including its children.
            string outerHtml = pathElement.OuterHTML;

            // Prepare a simple JSON object.
            var jsonObj = new { pathOuterHTML = outerHtml };
            string json = JsonSerializer.Serialize(jsonObj, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to a file.
            const string jsonFile = "path.json";
            File.WriteAllText(jsonFile, json);

            Console.WriteLine($"Saved {jsonFile}");
        }
    }
}
