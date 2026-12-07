// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 10, SplinePathBuilder.TraceSmoother =
//       ImageTraceSmoother(3), assign the configured path builder before tracing a local single-frame GIF
//       image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the single‑frame GIF image that exists in the working directory
        const string inputFile = "image.gif";
        const string outputFile = "output.svg";

        // Create a new (empty) SVG document as required – it is not used for vectorization
        using (var dummyDoc = new SVGDocument())
        {
            // Configure vectorization: limit colors to 10 and use a SplinePathBuilder
            // with a TraceSmoother of severity 3
            var configuration = new ImageVectorizerConfiguration
            {
                ColorsLimit = 10,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(3)
                }
            };

            // Initialise the vectorizer with the custom configuration
            var vectorizer = new ImageVectorizer
            {
                Configuration = configuration
            };

            // Vectorize the GIF image – the method returns a new SVGDocument
            using (SVGDocument document = vectorizer.Vectorize(inputFile))
            {
                // Save the resulting SVG
                document.Save(outputFile);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
