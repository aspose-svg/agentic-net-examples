// Task: Parse "hwb(180 20% 30%)" using Color.FromString, convert to RGB with ToRgbString, and save the
//       result to a local text file.

using System;
using System.IO;
using Aspose.Svg.Drawing;
using Color = Aspose.Svg.Drawing.Color;

class Program
{
    static void Main()
    {
        // Parse the HWB color string with commas as required by the parser.
        Color color = Color.FromString("hwb(180, 20%, 30%)");

        // Convert the parsed color to an RGB string.
        string rgbString = color.ToRgbString();

        // Save the result to a text file in the working directory.
        const string outputPath = "output.txt";
        File.WriteAllText(outputPath, rgbString);

        // Inform the user about the created file.
        Console.WriteLine($"Saved {outputPath}");
    }
}
