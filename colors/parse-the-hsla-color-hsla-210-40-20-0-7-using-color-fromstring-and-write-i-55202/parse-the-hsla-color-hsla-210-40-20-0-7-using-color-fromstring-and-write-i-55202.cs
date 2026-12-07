// Task: Parse the HSLA color "hsla(210,40%,20%,0.7)" using Color.FromString and write its HEX string to
//       hsla_hex.txt.

using System;
using System.IO;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        // Parse the HSLA color string using Aspose.SVG's Color.FromString
        Color color = Color.FromString("hsla(210,40%,20%,0.7)");

        // Convert the parsed color to a HEX representation (includes alpha)
        string hexString = color.ToRgbaHexString();

        // Write the HEX string to a text file in the current working directory
        File.WriteAllText("hsla_hex.txt", hexString);

        // Inform the user about the output
        Console.WriteLine("Saved hsla_hex.txt");
    }
}
