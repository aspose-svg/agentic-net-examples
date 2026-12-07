// Task: Parse the LCH color "lch(80 40 200)" using Color.FromString, convert to RGBA HEX via
//       ToRgbaHexString, and store result in lch_rgbahex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the LCH color string.
        Color color = Color.FromString("lch(80, 40, 200)");

        // Convert the color to an 8‑digit RGBA HEX string (#RRGGBBAA).
        string rgbaHex = color.ToRgbaHexString();

        // Write the result to a text file in the working directory.
        File.WriteAllText("lch_rgbahex.txt", rgbaHex);

        // Inform the user about the created file.
        Console.WriteLine("Saved lch_rgbahex.txt");
    }
}
