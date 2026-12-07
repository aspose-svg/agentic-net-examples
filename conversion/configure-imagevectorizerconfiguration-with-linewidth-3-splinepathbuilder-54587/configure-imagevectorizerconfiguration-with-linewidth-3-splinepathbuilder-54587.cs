// Task: Configure ImageVectorizerConfiguration with LineWidth = 3, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), assign the configured path builder before tracing a local single-frame
//       PNG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the local single‑frame PNG image (must exist in the working directory)
        const string inputImage = "image.png";

        // Create a new (empty) SVG document as required – it is not used for vectorization
        using (var emptyDoc = new SVGDocument())
        {
            // No elements are added; the document is simply instantiated and disposed.
        }

        // Configure the vectorizer: set line width and a custom SplinePathBuilder with simplifier
        var configuration = new ImageVectorizerConfiguration
        {
            LineWidth = 3,
            PathBuilder = new SplinePathBuilder
            {
                // Simplify traced paths with a tolerance of 0.3
                TraceSimplifier = new ImageTraceSimplifier(0.3f)
            }
        };

        // Initialise the ImageVectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image and obtain the resulting SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputImage))
        {
            // Save the vectorized result as SVG
            const string outputSvg = "output.svg";
            document.Save(outputSvg);
            Console.WriteLine($"Saved {outputSvg}");
        }
    }
}
