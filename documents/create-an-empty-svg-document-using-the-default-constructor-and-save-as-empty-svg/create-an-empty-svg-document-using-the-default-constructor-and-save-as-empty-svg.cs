// Task: Create an empty SVG document using the default constructor and save as empty.svg.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path for the output SVG file (relative to the working directory)
        string outputPath = "empty.svg";

        // Create an empty SVG document using the default constructor
        using (SVGDocument document = new SVGDocument())
        {
            // Save the empty document to the specified file
            document.Save(outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
