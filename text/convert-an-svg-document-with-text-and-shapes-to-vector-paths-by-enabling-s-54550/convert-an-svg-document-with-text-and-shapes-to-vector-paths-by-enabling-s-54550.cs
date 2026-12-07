// Task: Convert an SVG document with text and shapes to vector paths by enabling
//       SVGSaveOptions.VectorizeText and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input SVG containing both text and shapes
        const string inputFile = "input.svg";
        // Output SVG where text is converted to vector paths
        const string outputFile = "output_vectorized.svg";

        // Load the SVG document from the input file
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
