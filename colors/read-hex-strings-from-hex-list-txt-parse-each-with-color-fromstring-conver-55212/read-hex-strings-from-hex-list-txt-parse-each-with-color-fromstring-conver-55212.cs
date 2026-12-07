// Task: Read HEX strings from hex_list.txt, parse each with Color.FromString, convert using ToRgbString, and
//       write rgb_output.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        const string inputFile = "hex_list.txt";
        const string outputFile = "rgb_output.txt";

        // Ensure the input file exists; if not, create a default one.
        if (!File.Exists(inputFile))
        {
            var defaultHexes = new[]
            {
                "#ff0000",
                "#00ff00",
                "#0000ff"
            };
            File.WriteAllLines(inputFile, defaultHexes);
        }

        // Read all HEX strings (one per line)
        string[] hexLines = File.ReadAllLines(inputFile);

        var rgbLines = new List<string>(hexLines.Length);
        foreach (string hex in hexLines)
        {
            if (string.IsNullOrWhiteSpace(hex))
                continue;

            // Parse the HEX color and convert it to an RGB string
            Color color = Color.FromString(hex.Trim());
            string rgb = color.ToRgbString();

            rgbLines.Add(rgb);
        }

        // Write the resulting RGB strings to the output file (creates the file even if empty)
        File.WriteAllLines(outputFile, rgbLines);

        Console.WriteLine($"Saved {outputFile}");
    }
}
