// Task: Parse the HEX color "#1A2B3C" with Color.FromString and save its RGB string to output.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the HEX color string using Aspose.SVG's Color.FromString
        Color color = Color.FromString("#1A2B3C");

        // Convert the parsed color to an RGB string (e.g., "rgb(26, 43, 60)")
        string rgbString = color.ToRgbString();

        // Write the RGB string to a text file in the working directory
        File.WriteAllText("output.txt", rgbString);

        // Inform the user that the file has been created
        Console.WriteLine("Saved output.txt");
    }
}
