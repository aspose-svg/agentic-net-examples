// Task: Load an SVG, convert hexadecimal #FF4500 to RGB equivalent and save the conversion output in a JSON
//       file.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        using (var document = new SVGDocument("input.svg"))
        {
            // Parse the hexadecimal color
            Color hexColor = Color.FromString("#FF4500");

            // Convert to RGB string representation
            string rgbString = hexColor.ToRgbString(); // e.g., "rgb(255, 69, 0)"

            // Prepare a simple JSON object with the conversion result
            var conversionResult = new
            {
                hex = "#FF4500",
                rgb = rgbString
            };

            // Serialize the object to JSON
            string json = JsonSerializer.Serialize(conversionResult, new JsonSerializerOptions { WriteIndented = true });

            // Save the JSON to a file in the working directory
            const string outputPath = "output.json";
            File.WriteAllText(outputPath, json);

            // Inform the user
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
