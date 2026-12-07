// Task: Parse the CSS color "hsl(0,100%,50%)" using Color.FromString, convert to RGBA HEX via
//       ToRgbaHexString, and write to hsl_rgbahex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing; // Provides the Color class

class Program
{
    static void Main()
    {
        // Parse the HSL color string using Aspose.SVG's Color.FromString
        Color color = Color.FromString("hsl(0,100%,50%)");

        // Convert the parsed color to an RGBA hex string (#RRGGBBAA)
        string rgbaHex = color.ToRgbaHexString();

        // Write the resulting hex string to a text file in the working directory
        const string outputFile = "hsl_rgbahex.txt";
        File.WriteAllText(outputFile, rgbaHex);

        // Inform the user about the created file
        Console.WriteLine($"Saved {outputFile}");
    }
}
