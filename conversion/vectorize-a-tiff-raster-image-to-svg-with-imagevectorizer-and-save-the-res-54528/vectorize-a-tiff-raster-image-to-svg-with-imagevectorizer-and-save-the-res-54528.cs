// Task: Vectorize a TIFF raster image to SVG with ImageVectorizer and save the resulting SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input TIFF raster image (must exist in the working directory)
        string inputFile = "image.tiff";

        // Output SVG file path
        string outputFile = "image-vectorized.svg";

        // Create an ImageVectorizer instance (default configuration)
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the raster image and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG to the specified file
            document.Save(outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
