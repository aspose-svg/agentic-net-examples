// Task: Set ImageVectorizerConfiguration.ColorsLimit to 4 before vectorizing a JPEG image and save SVG.

using System;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input JPEG image (must exist in the working directory)
        const string inputFile = "image.jpg";

        // Output SVG file
        const string outputFile = "output.svg";

        // Create a configuration object and set the maximum number of colors to 4
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 4
        };

        // Initialize the vectorizer with the configuration
        ImageVectorizer vectorizer = new ImageVectorizer(configuration);

        // Vectorize the JPEG image and save the resulting SVG
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
