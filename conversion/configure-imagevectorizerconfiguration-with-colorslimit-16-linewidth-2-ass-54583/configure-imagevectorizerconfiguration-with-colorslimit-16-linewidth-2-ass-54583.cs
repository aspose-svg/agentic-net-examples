// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 16, LineWidth = 2, assign the configured
//       path builder before tracing a local single-frame TIFF image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document (no source file is loaded)
        using var emptyDoc = new SVGDocument();

        // Configure the path builder (default BezierPathBuilder)
        var pathBuilder = new BezierPathBuilder();

        // Set up vectorization configuration with required options
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 16,
            LineWidth = 2,
            PathBuilder = pathBuilder
        };

        // Initialize the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the local single‑frame TIFF image
        using SVGDocument document = vectorizer.Vectorize("image.tiff");

        // Save the resulting SVG
        string outputFile = "output.svg";
        document.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
