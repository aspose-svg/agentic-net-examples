// Task: Configure ImageVectorizerConfiguration with SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.5), assign the configured path builder before tracing a local single-frame
//       JPG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document (not loaded from any file)
        using var emptyDoc = new SVGDocument();

        // Configure the vectorizer: use SplinePathBuilder with a simplifier tolerance of 0.5
        var configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = new SplinePathBuilder
            {
                TraceSimplifier = new ImageTraceSimplifier(0.5f)
            }
        };

        // Initialize the vectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the local single‑frame JPG image (image.jpg) and obtain the SVG document
        using var svgDocument = vectorizer.Vectorize("image.jpg");

        // Save the resulting SVG
        const string outputFile = "output.svg";
        svgDocument.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
