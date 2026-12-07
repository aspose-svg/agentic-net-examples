// Task: Vectorize a local BMP image with ImageVectorizer, access the resulting SVGDocument, and save its
//       vector paths to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the BMP image located in the working directory
        const string inputBmp = "image.bmp";

        // Output SVG file name
        const string outputSvg = "vectorized.svg";

        // Initialize the ImageVectorizer with default configuration
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the BMP image and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputBmp))
        {
            // Save the vectorized SVG document to a file
            document.Save(outputSvg);
        }

        Console.WriteLine($"Saved {outputSvg}");
    }
}
