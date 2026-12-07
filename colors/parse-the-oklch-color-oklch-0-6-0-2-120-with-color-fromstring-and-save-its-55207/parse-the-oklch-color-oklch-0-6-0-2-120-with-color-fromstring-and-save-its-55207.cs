// Task: Parse the OKLCH color "oklch(0.6 0.2 120)" with Color.FromString and save its HEX string to
//       oklch_hex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the OKLCH color string using Aspose.Svg.Drawing.Color.FromString
        string oklchString = "oklch(0.6, 0.2, 120)";
        Color color = Color.FromString(oklchString);

        // Convert the parsed color to a normalized HEX representation
        string hex = color.ToRgbHexString();

        // Write the HEX string to a text file in the working directory
        File.WriteAllText("oklch_hex.txt", hex);

        // Inform the user about the output
        Console.WriteLine("Saved oklch_hex.txt");
    }
}
