// Task: Load an SVG, set VectorizeText = true on SVGSaveOptions, and save the vectorized SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output file that will contain the vectorized text
        const string outputFile = "input_vectorized.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Configure save options to vectorize text elements
            SVGSaveOptions saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the document with the specified options
            document.Save(outputFile, saveOptions);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
