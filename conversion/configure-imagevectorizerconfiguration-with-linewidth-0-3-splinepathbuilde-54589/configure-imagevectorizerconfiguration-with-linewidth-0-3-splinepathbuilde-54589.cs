// Task: Configure ImageVectorizerConfiguration with LineWidth = 0.3, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.9), assign the configured path builder before tracing a local single-frame
//       BMP image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the local single‑frame BMP image
        const string imagePath = "image.bmp";

        // Create a new (empty) SVG document as required (not used for vectorization)
        using (var emptyDoc = new SVGDocument())
        {
            // Configure vectorization: set line width and a SplinePathBuilder with a simplifier
            var configuration = new ImageVectorizerConfiguration
            {
                LineWidth = 0.3f,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.9f)
                }
            };

            // Initialise the vectorizer with the custom configuration
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the BMP image – this returns a populated SVGDocument
            using (SVGDocument document = vectorizer.Vectorize(imagePath))
            {
                // Save the resulting SVG
                const string outputFile = "output.svg";
                document.Save(outputFile);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
