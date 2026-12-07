// Task: Configure ImageVectorizerConfiguration with LineWidth = 0.8, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), assign the configured path builder before tracing a local single-frame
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

        // Configure vectorization: set line width and a spline path builder with a simplifier
        var configuration = new ImageVectorizerConfiguration
        {
            LineWidth = 0.8f,
            PathBuilder = new SplinePathBuilder
            {
                TraceSimplifier = new ImageTraceSimplifier(0.3f)
            }
        };

        // Create a new (empty) SVG document as required (not used for vectorization)
        using var emptyDocument = new SVGDocument();

        // Initialize the vectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the BMP image and obtain the resulting SVG document
        using var svgDocument = vectorizer.Vectorize(imagePath);

        // Save the vectorized SVG to a file in the working directory
        const string outputFile = "output.svg";
        svgDocument.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
