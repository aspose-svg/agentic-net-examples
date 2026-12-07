// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 8, assign the configured path builder
//       before tracing a local single-frame PNG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create an empty SVG document as required (not used for vectorization)
        using (SVGDocument _ = new SVGDocument())
        {
            // Configure the vectorizer: limit colors to 8 and assign a path builder
            var pathBuilder = new BezierPathBuilder(); // default builder
            var configuration = new ImageVectorizerConfiguration
            {
                ColorsLimit = 8,
                PathBuilder = pathBuilder
            };

            // Initialize the vectorizer with the configuration
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the local single‑frame PNG image (image.png)
            using (SVGDocument document = vectorizer.Vectorize("image.png"))
            {
                // Save the resulting SVG
                document.Save("output.svg");
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
