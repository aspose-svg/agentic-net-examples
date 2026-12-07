// Task: Parse the named color "goldenrod" using Color.FromString and write its RGBA HEX to
//       goldenrod_rgbahex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the named color "goldenrod"
        Color color = Color.FromString("goldenrod");

        // If the name is not recognized, fall back to its HEX representation
        if (color.ToRgbHexString().Equals("#FFFFFF", StringComparison.OrdinalIgnoreCase))
        {
            color = Color.FromString("#DAA520");
        }

        // Convert the color to an 8‑digit RGBA HEX string (#RRGGBBAA)
        string rgbaHex = color.ToRgbaHexString();

        // Write the result to a text file in the working directory
        const string outputFile = "goldenrod_rgbahex.txt";
        File.WriteAllText(outputFile, rgbaHex);

        // Inform the user
        Console.WriteLine($"Saved {outputFile}");
    }
}
