// Task: Set ImageVectorizerConfiguration.ColorsLimit to 8 before vectorizing a JPEG image and save the
//       reduced-color SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Prepare vectorization configuration with a reduced color palette (8 colors)
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8
        };

        // Create an ImageVectorizer using the configuration
        ImageVectorizer vectorizer = new ImageVectorizer(configuration);

        // Vectorize the JPEG image (image.jpg) located in the working directory
        using (SVGDocument document = vectorizer.Vectorize("image.jpg"))
        {
            // Save the resulting SVG with reduced colors
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
