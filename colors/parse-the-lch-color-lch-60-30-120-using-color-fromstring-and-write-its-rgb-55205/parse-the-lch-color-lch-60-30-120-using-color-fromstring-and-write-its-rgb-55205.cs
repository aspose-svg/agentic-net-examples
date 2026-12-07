// Task: Parse the LCH color "lch(60 30 120)" using Color.FromString and write its RGB string to lch_rgb.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the LCH color string using Aspose.SVG's Color.FromString
        Color color = Color.FromString("lch(60, 30, 120)");

        // Convert the parsed color to an RGB string (e.g., "rgb(255, 0, 0)")
        string rgbString = color.ToRgbString();

        // Write the RGB string to a text file in the working directory
        File.WriteAllText("lch_rgb.txt", rgbString);

        // Inform the user about the output
        Console.WriteLine("Saved lch_rgb.txt");
    }
}
