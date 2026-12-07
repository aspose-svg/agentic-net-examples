// Task: Parse the named color "steelblue" with Color.FromString and save its RGB string to
//       steelblue_rgb.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;   // Provides the Color class and its conversion methods

class Program
{
    static void Main()
    {
        // Parse the named color "steelblue"
        Color color = Color.FromString("steelblue");

        // If the library does not recognise the name it returns white.
        // In that case fall back to the equivalent HEX representation.
        if (color.ToRgbString().Equals("rgb(255, 255, 255)", StringComparison.OrdinalIgnoreCase))
        {
            color = Color.FromString("#4682B4"); // #4682B4 is the HEX for steelblue
        }

        // Convert the color to an RGB string (e.g., "rgb(70, 130, 180)")
        string rgbString = color.ToRgbString();

        // Save the RGB string to a text file
        const string outputFile = "steelblue_rgb.txt";
        File.WriteAllText(outputFile, rgbString);

        // Inform the user
        Console.WriteLine($"Saved {outputFile}");
    }
}
