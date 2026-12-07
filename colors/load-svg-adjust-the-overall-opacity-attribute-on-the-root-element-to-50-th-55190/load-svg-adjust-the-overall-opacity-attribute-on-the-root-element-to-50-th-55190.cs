// Task: Load SVG, adjust the overall opacity attribute on the root element to 50%, then save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Set the overall opacity of the root <svg> element to 50%
            document.RootElement.SetAttribute("opacity", "0.5");

            // Save the modified SVG back to a new file
            document.Save(outputPath);
        }

        // Inform the user about the produced file
        Console.WriteLine("Saved output.svg");
    }
}
