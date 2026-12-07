// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 20, SplinePathBuilder.TraceSmoother =
//       ImageTraceSmoother(6), assign the configured path builder before tracing a local single-frame JPG
//       image, vectorize it, and save SVG.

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
            // Set up vectorization configuration
            ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
            {
                ColorsLimit = 20,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(6)
                }
            };

            // Initialize the vectorizer with the configuration
            ImageVectorizer vectorizer = new ImageVectorizer
            {
                Configuration = configuration
            };

            // Vectorize the local single‑frame JPG image
            using (SVGDocument document = vectorizer.Vectorize("image.jpg"))
            {
                // Save the resulting SVG
                document.Save("output.svg");
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
