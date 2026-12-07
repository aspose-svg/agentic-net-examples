// Task: Load an SVG, convert hexadecimal #1A2B3C to RGB and write the result to a text file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load the SVG file (the document is not used further, but loading demonstrates the required step)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Parse the hexadecimal color string and convert it to an RGB representation
            Color color = Color.FromString("#1A2B3C");
            string rgb = color.ToRgbString(); // e.g., "rgb(26, 43, 60)"

            // Write the RGB string to a text file in the working directory
            const string outputFile = "color.txt";
            File.WriteAllText(outputFile, rgb);

            // Inform the user about the created file
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
