// Task: Vectorize a BMP image file and receive an SVGDocument via ImageVectorizer.Vectorize call; save the
//       returned SVGDocument to a local SVG file.

using System;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize the ImageVectorizer with default settings
        var vectorizer = new ImageVectorizer();

        // Vectorize the BMP image file and obtain an SVGDocument
        using var svgDocument = vectorizer.Vectorize("image.bmp");

        // Save the resulting SVG document to a file
        svgDocument.Save("output.svg");

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
