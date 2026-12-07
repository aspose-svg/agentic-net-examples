// Task: Parse the CMYK color "cmyk(0,0,0,0)" using Color.FromString and write its RGB string to
//       cmyk_rgb.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        // Parse the CMYK color string using Aspose.SVG's Color.FromString
        Color color = Color.FromString("cmyk(0,0,0,0)");

        // Convert the parsed color to an RGB string (e.g., "rgb(255, 255, 255)")
        string rgbString = color.ToRgbString();

        // Write the RGB string to a text file in the current working directory
        File.WriteAllText("cmyk_rgb.txt", rgbString);

        // Inform the user about the output
        Console.WriteLine("Saved cmyk_rgb.txt");
    }
}
