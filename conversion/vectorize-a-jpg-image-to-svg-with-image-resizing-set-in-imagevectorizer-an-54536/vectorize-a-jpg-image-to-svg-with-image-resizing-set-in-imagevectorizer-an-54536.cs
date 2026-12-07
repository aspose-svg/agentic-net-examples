// Task: Vectorize a JPG image to SVG with image resizing set in ImageVectorizer and store the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input JPEG image and output SVG file names (relative to the working directory)
        string inputImage = "image.jpg";
        string outputSvg = "output.svg";

        // Configure the vectorizer – set an image size limit to trigger resizing during vectorization
        var configuration = new ImageVectorizerConfiguration
        {
            // Example limit; adjust as needed. The value is the maximum width × height.
            ImageSizeLimit = 200_000
        };

        // Initialize the ImageVectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the JPEG image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputImage))
        {
            // Save the resulting SVG to the specified file
            document.Save(outputSvg);
        }

        Console.WriteLine($"Saved {outputSvg}");
    }
}
