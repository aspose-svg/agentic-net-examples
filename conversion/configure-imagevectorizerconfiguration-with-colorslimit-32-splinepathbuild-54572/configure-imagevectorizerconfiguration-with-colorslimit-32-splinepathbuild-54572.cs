// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 32, SplinePathBuilder.TraceSmoother =
//       ImageTraceSmoother(5), assign the configured path builder before tracing a local single-frame TIFF
//       image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create an empty SVG document as required (not used for vectorization)
        using var emptyDoc = new SVGDocument();

        // Configure vectorization: limit colors to 32 and use a SplinePathBuilder with a smoother severity of 5
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 32,
            PathBuilder = new SplinePathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(5)
            }
        };

        // Initialize the vectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the local single‑frame TIFF image (image.tiff) and obtain an SVG document
        using var svgDocument = vectorizer.Vectorize("image.tiff");

        // Save the resulting SVG to the working directory
        svgDocument.Save("output.svg");

        Console.WriteLine("Saved output.svg");
    }
}
