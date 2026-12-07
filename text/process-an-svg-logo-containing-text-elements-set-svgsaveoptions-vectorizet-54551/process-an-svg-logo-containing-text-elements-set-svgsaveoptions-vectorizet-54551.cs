// Task: Process an SVG logo containing text elements, set SVGSaveOptions.VectorizeText to true, and export
//       the fully vectorized SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the SVG logo that contains text elements (input.svg is in the working directory)
        using var document = new SVGDocument("input.svg");

        // Configure save options to vectorize all text elements into paths
        var saveOptions = new SVGSaveOptions
        {
            VectorizeText = true
        };

        // Save the fully vectorized SVG to a new file
        string outputPath = "output_vectorized.svg";
        document.Save(outputPath, saveOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
