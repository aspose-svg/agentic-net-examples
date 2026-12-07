// Task: Load an SVG, set a single transform attribute to matrix(1 0 0 1 50 100) scale(1.2) without replacing
//       the translation, and save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            var svgElement = document.RootElement;

            // Set the transform attribute to include translation and scaling.
            // The translation matrix (1 0 0 1 50 100) moves the content,
            // and the subsequent scale(1.2) enlarges it without removing the translation.
            svgElement.SetAttribute("transform", "matrix(1 0 0 1 50 100) scale(1.2)");

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
