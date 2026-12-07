// Task: Convert a simple icon PNG with limited colors to SVG, producing concise vector paths suitable for
//       web use; save the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Configure vectorizer for a compact SVG suitable for web use
        var pathBuilder = new BezierPathBuilder
        {
            TraceSmoother = new ImageTraceSmoother(4),
            ErrorThreshold = 10,
            MaxIterations = 20
        };

        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8,      // limit palette to keep SVG small
            LineWidth = 1,        // thin strokes for icons
            PathBuilder = pathBuilder
        };

        // Initialize the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG icon (image.png must exist in the working directory)
        using SVGDocument document = vectorizer.Vectorize("image.png");

        // Save the generated SVG
        const string outputFile = "icon-vectorized.svg";
        document.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
