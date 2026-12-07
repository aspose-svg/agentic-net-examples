// Task: Create a new SVG document programmatically and save it as an SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Define the output file name (relative to the working directory)
        string outputPath = "output.svg";

        // Create an empty SVG document using the default constructor
        using (SVGDocument document = new SVGDocument())
        {
            // The document is empty; additional elements could be added here if needed

            // Save the empty SVG document to a file
            document.Save(outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
