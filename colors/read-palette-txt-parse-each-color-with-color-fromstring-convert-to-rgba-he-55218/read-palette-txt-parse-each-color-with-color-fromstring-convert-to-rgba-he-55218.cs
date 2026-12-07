// Task: Read palette.txt, parse each color with Color.FromString, convert to RGBA HEX via ToRgbaHexString,
//       and generate palette_rgbahex.txt.

// Program.cs
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        const string inputFile = "palette.txt";
        const string outputFile = "palette_rgbahex.txt";

        // Ensure the input file exists; create a sample if it does not.
        if (!File.Exists(inputFile))
        {
            var sampleColors = new List<string>
            {
                "#ff0000",                 // red in HEX
                "rgb(0, 255, 0)",          // green in RGB
                "rgba(0, 0, 255, 0.5)",    // semi‑transparent blue
                "black"                    // named color
            };
            File.WriteAllLines(inputFile, sampleColors);
        }

        // Read all non‑empty lines from the palette file.
        var lines = File.ReadAllLines(inputFile);
        var outputLines = new List<string>();

        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0)
                continue; // skip empty lines

            // Parse the color string using Aspose.Svg.Drawing.Color.FromString
            Color color = Color.FromString(trimmed);

            // Convert to 8‑digit RGBA HEX string.
            string rgbaHex = color.ToRgbaHexString();

            outputLines.Add(rgbaHex);
        }

        // Write the resulting RGBA HEX values to the output file.
        File.WriteAllLines(outputFile, outputLines);

        Console.WriteLine($"Saved {outputFile}");
    }
}
