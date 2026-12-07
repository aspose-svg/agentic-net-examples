// Task: Vectorize a PNG image to SVG applying color quantization via ImageVectorizer and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input PNG file (must exist in the working directory)
        const string inputFile = "image.png";

        // Output SVG file
        const string outputFile = "output.svg";

        // Configure the vectorizer to limit the number of colors (color quantization)
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8 // Adjust as needed for desired quantization level
        };

        // Initialize the ImageVectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image to an SVGDocument
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting SVG
        document.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
