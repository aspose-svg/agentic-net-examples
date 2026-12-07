// Task: Parse "hwb(210 10% 20%)" using Color.FromString, convert to RGB with ToRgbString, and save the
//       result to a local text file.

using System;
using System.IO;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        // Parse the HWB color string using Aspose.SVG's Color.FromString
        Color color = Color.FromString("hwb(210, 10%, 20%)");

        // Convert the parsed color to an RGB string representation
        string rgbString = color.ToRgbString();

        // Save the RGB string to a local text file
        const string outputFile = "output.txt";
        File.WriteAllText(outputFile, rgbString);

        // Inform the user about the created file
        Console.WriteLine($"Saved {outputFile}");
    }
}
