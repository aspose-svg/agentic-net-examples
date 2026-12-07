// Task: Set ColorsLimit to 8 for a PNG image with clear edges, vectorize using ImageVectorizer, and save
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Configure vectorizer to limit the palette to 8 colors
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8
        };

        // Create the vectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image and save the resulting SVG
        using (SVGDocument document = vectorizer.Vectorize("image.png"))
        {
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
