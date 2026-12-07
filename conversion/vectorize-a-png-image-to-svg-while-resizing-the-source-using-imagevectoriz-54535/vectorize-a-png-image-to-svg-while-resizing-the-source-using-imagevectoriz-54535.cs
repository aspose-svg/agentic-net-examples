// Task: Vectorize a PNG image to SVG while resizing the source using ImageVectorizer and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input PNG file (present in the working directory)
        const string inputFile = "image.png";
        // Output SVG file
        const string outputFile = "output.svg";

        // Configure the vectorizer:
        // - ImageSizeLimit resizes the source image to the given maximum dimension.
        // - ColorsLimit reduces the number of colors used in the vectorized output.
        var configuration = new ImageVectorizerConfiguration
        {
            ImageSizeLimit = 200, // resize longest side to 200 px (adjust as needed)
            ColorsLimit = 8
        };

        // Create the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image and save the resulting SVG
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
