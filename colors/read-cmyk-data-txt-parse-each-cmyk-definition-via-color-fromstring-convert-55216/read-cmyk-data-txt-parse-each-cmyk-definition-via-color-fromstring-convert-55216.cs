// Task: Read cmyk_data.txt, parse each CMYK definition via Color.FromString, convert to HEX using
//       ToRgbHexString, and output to cmyk_hex.txt.

// Program.cs
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Svg.Drawing; // Color class with FromString and ToRgbHexString

class Program
{
    static void Main()
    {
        const string inputFile = "cmyk_data.txt";
        const string outputFile = "cmyk_hex.txt";

        // If the input file does not exist, create it with a few sample CMYK strings.
        if (!File.Exists(inputFile))
        {
            // Sample CMYK definitions in CSS-like format.
            string[] sampleData =
            {
                "cmyk(0%, 100%, 100%, 0%)",   // pure red
                "cmyk(100%, 0%, 0%, 0%)",    // pure cyan
                "cmyk(0%, 0%, 0%, 100%)",    // black
                "cmyk(0%, 0%, 0%, 0%)"       // white
            };
            File.WriteAllLines(inputFile, sampleData);
        }

        // Read all non‑empty lines from the input file.
        string[] lines = File.ReadAllLines(inputFile);
        var hexResults = new List<string>();

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.Length == 0)
                continue; // skip empty lines

            // Parse the CMYK string using Color.FromString (as required).
            Color color = Color.FromString(line);

            // Convert the parsed color to a normalized 6‑digit HEX string.
            string hex = color.ToRgbHexString();

            hexResults.Add(hex);
        }

        // Write the HEX values to the output file.
        File.WriteAllLines(outputFile, hexResults);

        Console.WriteLine($"Saved {outputFile}");
    }
}
