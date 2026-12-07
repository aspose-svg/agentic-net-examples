// Task: Vectorize a static GIF image with ImageVectorizer and save the traced paths in an SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input GIF image (must exist in the working directory)
        const string inputFile = "image.gif";

        // Output SVG file that will contain the vectorized paths
        const string outputFile = "image-vectorized.svg";

        // Initialize the ImageVectorizer with default configuration
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the raster GIF image and obtain an SVGDocument
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting SVG document to the specified file
        document.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
