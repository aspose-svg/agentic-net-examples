// Task: Parse the HSL color "hsl(210,40%,20%)" with Color.FromString and save its RGB string into
//       hsl_to_rgb.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the HSL color string using Aspose.Svg.Drawing.Color
        Color color = Color.FromString("hsl(210,40%,20%)");

        // Convert the parsed color to an RGB string (e.g., "rgb(34, 68, 102)")
        string rgbString = color.ToRgbString();

        // Write the RGB string to a text file in the working directory
        const string outputFile = "hsl_to_rgb.txt";
        File.WriteAllText(outputFile, rgbString);

        // Inform the user about the saved file
        Console.WriteLine($"Saved {outputFile}");
    }
}
