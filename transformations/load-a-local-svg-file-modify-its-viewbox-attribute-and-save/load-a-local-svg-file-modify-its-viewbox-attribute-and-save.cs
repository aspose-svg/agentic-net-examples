// Task: Load a local SVG file, modify its viewBox attribute, and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths to the input and output SVG files (relative to the working directory)
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Modify the viewBox attribute (example values)
            root.SetAttribute("viewBox", "0 0 800 600");

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
