// Task: Vectorize a PNG raster image to SVG using default ImageVectorizer settings and save the file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input raster image (PNG) located in the working directory
        const string inputFile = "image.png";

        // Output SVG file path
        const string outputFile = "image.svg";

        // Initialize the ImageVectorizer with default configuration
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the PNG image to an SVGDocument
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting SVG document
        document.Save(outputFile);

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
