// Task: Vectorize a PNG image to SVG using default ImageVectorizer settings and save the SVG file.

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

        // Create an ImageVectorizer with default configuration
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the PNG image to an SVGDocument
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting SVG document
        document.Save(outputFile);

        // Inform the user
        Console.WriteLine("Saved output.svg");
    }
}
