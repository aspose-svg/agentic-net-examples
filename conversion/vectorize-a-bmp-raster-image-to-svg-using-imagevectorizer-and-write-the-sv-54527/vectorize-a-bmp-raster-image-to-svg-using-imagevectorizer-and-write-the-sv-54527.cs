// Task: Vectorize a BMP raster image to SVG using ImageVectorizer and write the SVG document to disk.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input BMP raster image (must exist in the working directory)
        const string inputFile = "image.bmp";

        // Output SVG file path
        const string outputFile = "image-vectorized.svg";

        // Create an ImageVectorizer with default configuration
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the BMP image and obtain an SVGDocument
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting SVG document to disk
        document.Save(outputFile);

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
