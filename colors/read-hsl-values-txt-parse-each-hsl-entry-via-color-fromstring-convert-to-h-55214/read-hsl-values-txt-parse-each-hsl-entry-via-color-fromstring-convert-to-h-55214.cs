// Task: Read hsl_values.txt, parse each HSL entry via Color.FromString, convert to HEX with ToRgbHexString,
//       and store in hsl_hex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        const string inputFile = "hsl_values.txt";
        const string outputFile = "hsl_hex.txt";

        // If the input file does not exist, create it with sample HSL values.
        if (!File.Exists(inputFile))
        {
            string[] sampleValues =
            {
                "hsl(0, 100%, 50%)",      // red
                "hsl(120, 100%, 25%)",    // dark green
                "hsl(240, 100%, 75%)"     // light blue
            };
            File.WriteAllLines(inputFile, sampleValues);
        }

        // Read all non‑empty lines from the input file.
        string[] lines = File.ReadAllLines(inputFile);
        var hexValues = new string[lines.Length];
        int count = 0;

        foreach (string line in lines)
        {
            string trimmed = line.Trim();
            if (trimmed.Length == 0)
                continue; // skip empty lines

            // Parse the HSL string into a Color object.
            Color color = Color.FromString(trimmed);

            // Convert the color to a HEX string (#RRGGBB).
            string hex = color.ToRgbHexString();

            hexValues[count++] = hex;
        }

        // Write the resulting HEX values to the output file (one per line).
        using (var writer = new StreamWriter(outputFile, false))
        {
            for (int i = 0; i < count; i++)
            {
                writer.WriteLine(hexValues[i]);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
