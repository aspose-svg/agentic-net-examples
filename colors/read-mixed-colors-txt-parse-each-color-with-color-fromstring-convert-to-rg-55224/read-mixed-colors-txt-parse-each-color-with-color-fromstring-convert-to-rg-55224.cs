// Task: Read mixed_colors.txt, parse each color with Color.FromString, convert to RGB and HEX, and save to
//       combined_output.txt.

// Program.cs
using System;
using System.IO;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        const string inputFile = "mixed_colors.txt";
        const string outputFile = "combined_output.txt";

        // If the input file does not exist, create a small sample file.
        if (!File.Exists(inputFile))
        {
            string[] sampleColors = new[]
            {
                "red",
                "#ff31ca",
                "rgb(255, 49, 202)",
                "hsl(315, 100%, 60%)",
                "rgba(255, 49, 202, 0.5)"
            };
            File.WriteAllLines(inputFile, sampleColors);
        }

        string[] lines = File.ReadAllLines(inputFile);
        using (var writer = new StreamWriter(outputFile, false))
        {
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (line.Length == 0) continue; // skip empty lines

                // Parse the color string using Aspose.Svg.Drawing.Color.FromString
                Color color = Color.FromString(line);

                // Convert to RGB string (e.g., "rgb(255, 49, 202)")
                string rgb = color.ToRgbString();

                // Convert to HEX string (e.g., "#FF31CA")
                string hex = color.ToRgbHexString();

                // Write combined representation
                writer.WriteLine($"{line} -> {rgb} -> {hex}");
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
