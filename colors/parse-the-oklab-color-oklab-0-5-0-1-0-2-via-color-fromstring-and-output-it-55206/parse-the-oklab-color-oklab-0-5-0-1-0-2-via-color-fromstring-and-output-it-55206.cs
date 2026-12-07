// Task: Parse the OKLAB color "oklab(0.5 0.1 0.2)" via Color.FromString and output its RGBA HEX to
//       oklab_rgbahex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the OKLAB color string using Aspose.Svg.Drawing.Color.FromString
        Color color = Color.FromString("oklab(0.5, 0.1, 0.2)");

        // Convert the color to an 8‑digit RGBA HEX string (e.g., "#RRGGBBAA")
        string rgbaHex = color.ToRgbaHexString();

        // Write the HEX string to a text file in the working directory
        File.WriteAllText("oklab_rgbahex.txt", rgbaHex);

        // Inform the user about the created file
        Console.WriteLine("Saved oklab_rgbahex.txt");
    }
}
