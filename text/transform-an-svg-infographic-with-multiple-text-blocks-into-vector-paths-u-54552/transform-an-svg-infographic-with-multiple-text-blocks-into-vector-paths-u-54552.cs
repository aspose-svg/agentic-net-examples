// Task: Transform an SVG infographic with multiple text blocks into vector paths using
//       SVGSaveOptions.VectorizeText and save the output SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the SVG infographic that contains multiple text blocks.
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // Configure save options to vectorize all text elements into paths.
            SVGSaveOptions saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the transformed SVG.
            string outputFile = "text_vectorized.svg";
            document.Save(outputFile, saveOptions);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
