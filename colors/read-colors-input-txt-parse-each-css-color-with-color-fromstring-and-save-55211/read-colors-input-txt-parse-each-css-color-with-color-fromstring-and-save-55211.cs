// Task: Read colors_input.txt, parse each CSS color with Color.FromString, and save normalized HEX strings
//       to colors_normalized.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        const string inputPath = "colors_input.txt";
        const string outputPath = "colors_normalized.txt";

        // Create a sample input file if it does not exist
        if (!File.Exists(inputPath))
        {
            var sampleColors = new List<string>
            {
                "red",
                "#808080",
                "rgb(128, 128, 128)",
                "hsl(315, 100%, 60%)",
                "rgba(255, 0, 0, 0.5)"
            };
            File.WriteAllLines(inputPath, sampleColors);
        }

        // Read each line, parse with Color.FromString, and convert to normalized HEX
        var normalizedLines = new List<string>();
        foreach (string line in File.ReadAllLines(inputPath))
        {
            string trimmed = line.Trim();
            if (trimmed.Length == 0) continue; // skip empty lines

            // Parse the CSS color string
            Color color = Color.FromString(trimmed);

            // Convert to six‑digit RGB HEX (e.g. #FF33CC)
            string hex = color.ToRgbHexString();

            normalizedLines.Add(hex);
        }

        // Write the normalized HEX strings to the output file
        File.WriteAllLines(outputPath, normalizedLines);

        Console.WriteLine($"Saved {outputPath}");
    }
}
