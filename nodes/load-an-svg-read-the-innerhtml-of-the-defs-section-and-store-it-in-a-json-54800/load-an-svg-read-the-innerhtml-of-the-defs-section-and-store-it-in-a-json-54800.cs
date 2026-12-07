// Task: Load an SVG, read the InnerHTML of the <defs> section, and store it in a JSON configuration file.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the SVG file that contains a <defs> section.
        const string svgPath = "input.svg";

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Find the first <defs> element in the document.
            Element defsElement = document.QuerySelector("defs");
            if (defsElement == null)
                throw new InvalidOperationException("<defs> element not found in the SVG document.");

            // Retrieve the inner markup of the <defs> element.
            string defsInnerHtml = defsElement.InnerHTML;

            // Prepare a simple object to hold the JSON data.
            var jsonObject = new { defs = defsInnerHtml };

            // Serialize the object to JSON.
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to a file in the working directory.
            const string jsonPath = "defs.json";
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Saved {jsonPath}");
        }
    }
}
