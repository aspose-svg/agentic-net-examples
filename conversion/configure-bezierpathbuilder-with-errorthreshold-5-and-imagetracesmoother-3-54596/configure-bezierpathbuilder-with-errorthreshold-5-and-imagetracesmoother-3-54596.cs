// Task: Configure BezierPathBuilder with ErrorThreshold 5 and ImageTraceSmoother(3), vectorize a TIFF image,
//       and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Configure the path builder with the required settings
        var pathBuilder = new BezierPathBuilder
        {
            TraceSmoother = new ImageTraceSmoother(3),
            ErrorThreshold = 5
        };

        // Create the vectorizer configuration and assign the custom path builder
        var configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = pathBuilder
        };

        // Initialize the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the TIFF image (image.tiff must exist in the working directory)
        using SVGDocument document = vectorizer.Vectorize("image.tiff");

        // Save the resulting SVG
        document.Save("output.svg");

        Console.WriteLine("Saved output.svg");
    }
}
