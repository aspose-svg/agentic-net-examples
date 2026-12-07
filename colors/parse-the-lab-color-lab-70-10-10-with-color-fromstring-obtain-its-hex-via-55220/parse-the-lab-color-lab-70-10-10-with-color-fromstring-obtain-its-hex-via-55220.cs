// Task: Parse the LAB color "lab(70 10 -10)" with Color.FromString, obtain its HEX via ToRgbHexString, and
//       write to lab_hex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the LAB color string using Aspose.SVG's Color.FromString.
        // Note: The string must use commas to separate the components.
        Color labColor = Color.FromString("lab(70, 10, -10)");

        // Convert the parsed color to a normalized RGB HEX string.
        string hex = labColor.ToRgbHexString();

        // Write the HEX value to a text file in the current working directory.
        const string outputFile = "lab_hex.txt";
        File.WriteAllText(outputFile, hex);

        // Inform the user about the created file.
        Console.WriteLine($"Saved {outputFile}");
    }
}
