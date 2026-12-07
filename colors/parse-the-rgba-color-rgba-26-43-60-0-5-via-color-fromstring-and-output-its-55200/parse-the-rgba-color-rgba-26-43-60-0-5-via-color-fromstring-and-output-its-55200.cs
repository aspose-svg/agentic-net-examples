// Task: Parse the RGBA color "rgba(26,43,60,0.5)" via Color.FromString and output its RGBA HEX to
//       colors.hex.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the RGBA color string using Aspose.Svg.Drawing.Color.FromString
        Color color = Color.FromString("rgba(26,43,60,0.5)");

        // Convert the color to an 8‑digit RGBA HEX string (including alpha)
        string hex = color.ToRgbaHexString();

        // Write the HEX value to a file named colors.hex in the working directory
        File.WriteAllText("colors.hex", hex);

        // Inform the user that the file has been created
        Console.WriteLine("Saved colors.hex");
    }
}
