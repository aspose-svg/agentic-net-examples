// Task: Set BezierPathBuilder.TraceSmoother to ImageTraceSmoother(3) in
//       ImageVectorizerConfiguration.PathBuilder, vectorize a BMP image, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input BMP image and output SVG file names (relative to the working directory)
        string inputPath = "image.bmp";
        string outputPath = "output.svg";

        // Configure the vectorizer to use a BezierPathBuilder with a TraceSmoother severity of 3
        var configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = new BezierPathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(3)
            }
        };

        // Create the vectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the BMP image and obtain an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputPath);

        // Save the resulting SVG document
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
