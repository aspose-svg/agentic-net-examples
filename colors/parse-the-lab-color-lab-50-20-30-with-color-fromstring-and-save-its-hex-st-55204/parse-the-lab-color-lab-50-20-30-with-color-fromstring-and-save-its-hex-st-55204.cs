// Task: Parse the LAB color "lab(50 20 -30)" with Color.FromString and save its HEX string to lab_hex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the LAB color string using Aspose.Svg.Drawing.Color
        Color color = Color.FromString("lab(50, 20, -30)");

        // Convert the parsed color to a normalized HEX string
        string hex = color.ToRgbHexString();

        // Save the HEX string to a text file in the working directory
        File.WriteAllText("lab_hex.txt", hex);

        // Inform the user about the output
        Console.WriteLine("Saved lab_hex.txt");
    }
}
