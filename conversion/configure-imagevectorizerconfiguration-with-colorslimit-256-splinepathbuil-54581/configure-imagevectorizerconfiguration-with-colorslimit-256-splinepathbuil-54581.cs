// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 256, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), assign the configured path builder before tracing a local single-frame
//       JPG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the local single‑frame JPG image
        const string imageFile = "image.jpg";

        // Create a new (empty) SVG document as required (not used for vectorization)
        using var emptyDoc = new SVGDocument();

        // Configure vectorization: limit colors to 256 and use a SplinePathBuilder
        // with a simplifier that removes redundant points (threshold 0.3)
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 256,
            PathBuilder = new SplinePathBuilder
            {
                TraceSimplifier = new ImageTraceSimplifier(0.3f)
            }
        };

        // Initialise the vectorizer and assign the configuration
        var vectorizer = new ImageVectorizer
        {
            Configuration = configuration
        };

        // Vectorize the JPG image and obtain the resulting SVG document
        using SVGDocument svgDoc = vectorizer.Vectorize(imageFile);

        // Save the vectorized SVG to the working directory
        const string outputFile = "output.svg";
        svgDoc.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
