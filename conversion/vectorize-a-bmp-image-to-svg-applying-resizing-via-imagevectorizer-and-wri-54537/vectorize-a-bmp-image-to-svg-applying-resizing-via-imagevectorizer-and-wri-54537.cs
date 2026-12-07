// Task: Vectorize a BMP image to SVG applying resizing via ImageVectorizer and write the SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input BMP image (must exist in the working directory)
        const string inputFile = "image.bmp";

        // Output SVG file
        const string outputFile = "output.svg";

        // Configure vectorizer – set ImageSizeLimit to resize large images
        var config = new ImageVectorizerConfiguration
        {
            // Limit the maximal dimension (width or height) of the raster image before tracing
            ImageSizeLimit = 200,
            // Optional: reduce color palette to keep SVG size reasonable
            ColorsLimit = 8,
            // Optional: set line width for generated paths
            LineWidth = 1
        };

        // Create the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(config);

        // Vectorize the BMP image and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
