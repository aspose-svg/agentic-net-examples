// Task: Vectorize a PNG image to SVG applying both color quantization and resizing in ImageVectorizer and
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Configure vectorization: limit colors and resize the image.
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8,          // color quantization
            ImageSizeLimit = 200      // resize longest side to 200 pixels
        };

        // Create the vectorizer with the custom configuration.
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image and save the resulting SVG.
        using (SVGDocument document = vectorizer.Vectorize("image.png"))
        {
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
