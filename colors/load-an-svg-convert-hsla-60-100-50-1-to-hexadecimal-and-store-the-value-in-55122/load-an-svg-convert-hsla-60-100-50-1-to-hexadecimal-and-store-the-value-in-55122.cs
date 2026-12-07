// Task: Load an SVG, convert HSLA 60,100%,50%,1 to hexadecimal and store the value in a JSON file.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the SVG file (the content is not modified, but loading satisfies the task requirement)
        using (var document = new SVGDocument("input.svg"))
        {
            // Convert HSLA(60, 100%, 50%, 1) to a Color object
            // Saturation and Lightness are expressed as fractions (1.0 = 100%)
            var color = Color.FromHsla(60f, 1f, 0.5f, 1f);

            // Get the hexadecimal representation (RGB, alpha is 1 so it can be omitted)
            string hex = color.ToRgbHexString(); // e.g., "#FFFF00"

            // Prepare a simple JSON object containing the hex value
            var json = JsonSerializer.Serialize(new { hexColor = hex }, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to a file in the current working directory
            const string outputPath = "color.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
