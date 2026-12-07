// Task: Parse the OKLCH color "oklch(0.7 0.3 250)" with Color.FromString, convert to HEX using
//       ToRgbHexString, and write to oklch_hex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;   // Color class

class Program
{
    static void Main()
    {
        // Parse the OKLCH color string into a Color object (components must be comma‑separated)
        Color color = Color.FromString("oklch(0.7, 0.3, 250)");

        // Convert the Color to an RGB hex string (e.g., "#RRGGBB")
        string hex = color.ToRgbHexString();

        // Write the hex value to a text file in the current directory
        const string outputFile = "oklch_hex.txt";
        File.WriteAllText(outputFile, hex);

        // Inform the user about the created file
        Console.WriteLine($"Saved {outputFile}");
    }
}
