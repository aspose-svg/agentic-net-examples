// Task: Vectorize a BMP image to SVG using ImageVectorizer with color quantization and write the SVG file.

// Program.cs
using System;
using Aspose.Svg;                     // SVGDocument
using Aspose.Svg.ImageVectorization; // ImageVectorizer, ImageVectorizerConfiguration

class Program
{
    static void Main()
    {
        // Input BMP image (present in the working directory)
        const string inputFile = "image.bmp";
        // Output SVG file
        const string outputFile = "image-vectorized.svg";

        // Create a vectorizer and configure color quantization (ColorsLimit)
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Limit the number of colors to simplify the SVG
                ColorsLimit = 8
            }
        };

        // Vectorize the BMP image and obtain an SVG document
        using (var document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
