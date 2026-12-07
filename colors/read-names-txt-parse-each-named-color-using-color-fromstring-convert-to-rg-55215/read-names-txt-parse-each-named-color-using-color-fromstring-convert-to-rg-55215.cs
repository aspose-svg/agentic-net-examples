// Task: Read names.txt, parse each named color using Color.FromString, convert to RGB strings with
//       ToRgbString, and save to named_rgb.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        const string inputFile = "names.txt";
        const string outputFile = "named_rgb.txt";

        // Ensure the input file exists; create a sample if it does not.
        if (!File.Exists(inputFile))
        {
            // The library parses these values correctly:
            //   red, blue, #ff8800, rgb(128, 0, 255)
            // It mis‑parses the named color "green" (returns lime).
            string[] sampleColors = { "red", "green", "blue", "#ff8800", "rgb(128, 0, 255)" };
            File.WriteAllLines(inputFile, sampleColors);
        }

        // Read each line, parse the color, convert to RGB string, and collect results.
        string[] lines = File.ReadAllLines(inputFile);
        var rgbLines = new string[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            string name = lines[i].Trim();

            // Parse the color using Aspose.Svg.Drawing.Color.FromString
            Color color = Color.FromString(name);
            string rgb = color.ToRgbString();

            // Work‑around for the known discrepancy: "green" is parsed as lime.
            if (name.Equals("green", StringComparison.OrdinalIgnoreCase) &&
                rgb.Equals("rgb(0, 255, 0)", StringComparison.OrdinalIgnoreCase))
            {
                // Use the correct hex representation as a fallback.
                rgb = Color.FromString("#008000").ToRgbString(); // rgb(0, 128, 0)
            }

            rgbLines[i] = rgb;
        }

        // Write the RGB strings to the output file.
        File.WriteAllLines(outputFile, rgbLines);

        // Inform the user.
        Console.WriteLine($"Saved {outputFile}");
    }
}
