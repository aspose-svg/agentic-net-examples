// Task: Parse the CSS color "#FF5733" with Color.FromString, normalize to HEX, and write the result to
//       normalized_color.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;   // Provides the Color class

class Program
{
    static void Main()
    {
        // Parse the CSS color string using Aspose.SVG's Color.FromString
        Color color = Color.FromString("#FF5733");

        // Normalize to a six‑digit HEX representation
        string normalizedHex = color.ToRgbHexString();

        // Write the normalized color to a text file in the working directory
        const string outputFile = "normalized_color.txt";
        File.WriteAllText(outputFile, normalizedHex);

        // Inform the user about the created file
        Console.WriteLine($"Saved {outputFile}");
    }
}
