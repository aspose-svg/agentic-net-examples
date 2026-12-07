// Task: Read rgb_list.txt, parse each with Color.FromString, convert to RGBA HEX via ToRgbaHexString, and
//       write to rgbahex_output.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        const string inputFile = "rgb_list.txt";
        const string outputFile = "rgbahex_output.txt";

        // Create a sample input file if it does not exist.
        if (!File.Exists(inputFile))
        {
            string[] sampleLines =
            {
                "rgb(255, 0, 0)",          // red
                "#00FF00",                 // green
                "rgba(0, 0, 255, 0.5)"     // semi‑transparent blue
            };
            File.WriteAllLines(inputFile, sampleLines);
        }

        // Read each color string, parse it, convert to RGBA hex and collect results.
        string[] sourceLines = File.ReadAllLines(inputFile);
        string[] resultLines = new string[sourceLines.Length];

        for (int i = 0; i < sourceLines.Length; i++)
        {
            string line = sourceLines[i].Trim();
            // Parse the CSS color string.
            Color color = Color.FromString(line);
            // Convert to 8‑digit RGBA hex (#RRGGBBAA).
            resultLines[i] = color.ToRgbaHexString();
        }

        // Write the converted values to the output file.
        File.WriteAllLines(outputFile, resultLines);

        Console.WriteLine($"Saved {outputFile}");
    }
}
