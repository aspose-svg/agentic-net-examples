// Task: Parse the RGB color "rgb(26,43,60)" using Color.FromString and write its HEX representation to
//       result.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Parse the RGB color string using Aspose.Svg.Drawing.Color.FromString
        Color color = Color.FromString("rgb(26, 43, 60)");

        // Convert the parsed color to a normalized HEX representation
        string hex = color.ToRgbHexString();

        // Write the HEX string to a file named result.txt in the working directory
        const string outputFile = "result.txt";
        File.WriteAllText(outputFile, hex);

        // Inform the user about the created file
        Console.WriteLine($"Saved {outputFile}");
    }
}
