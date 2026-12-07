// Task: Parse the OKLAB color "oklab(0.4 0.05 0.1)" via Color.FromString, normalize to RGB string with
//       ToRgbString, and save to oklab_rgb.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the OKLAB color string into a Color object (components separated by commas)
        Color color = Color.FromString("oklab(0.4, 0.05, 0.1)");

        // Convert the color to an RGB string (e.g., "rgb(R, G, B)")
        string rgbString = color.ToRgbString();

        // Save the RGB representation to a text file
        File.WriteAllText("oklab_rgb.txt", rgbString);

        // Inform the user about the output
        Console.WriteLine("Saved oklab_rgb.txt");
    }
}
