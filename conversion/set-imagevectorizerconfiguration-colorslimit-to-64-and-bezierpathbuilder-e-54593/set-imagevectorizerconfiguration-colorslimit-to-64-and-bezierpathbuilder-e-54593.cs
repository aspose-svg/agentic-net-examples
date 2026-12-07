// Task: Set ImageVectorizerConfiguration.ColorsLimit to 64 and BezierPathBuilder.ErrorThreshold to 5 before
//       vectorizing a PNG image, then save SVG.

using System;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Configure vectorization: limit colors to 64 and set error threshold for Bezier path building.
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 64,
            PathBuilder = new BezierPathBuilder
            {
                ErrorThreshold = 5
            }
        };

        // Create the vectorizer with the custom configuration.
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image (image.png) located in the working directory.
        using var svgDocument = vectorizer.Vectorize("image.png");

        // Save the resulting SVG.
        svgDocument.Save("output.svg");

        Console.WriteLine("Saved output.svg");
    }
}
