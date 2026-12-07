// Task: Vectorize a PNG image to SVG using contour tracing in ImageVectorizer and save the SVG document.

using System;
using Aspose.Svg;                     // SVGDocument
using Aspose.Svg.ImageVectorization; // ImageVectorizer, ImageVectorizerConfiguration, BezierPathBuilder, ImageTraceSmoother

class Program
{
    static void Main()
    {
        // Input PNG file and output SVG file (relative paths)
        const string inputFile = "image.png";
        const string outputFile = "output.svg";

        // Configure contour tracing with a BezierPathBuilder
        var pathBuilder = new BezierPathBuilder
        {
            TraceSmoother = new ImageTraceSmoother(1),
            ErrorThreshold = 30,
            MaxIterations = 30
        };

        // Create vectorizer configuration and assign the path builder
        var configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = pathBuilder
        };

        // Initialize the ImageVectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
