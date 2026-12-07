// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 128, SplinePathBuilder.TraceSmoother =
//       ImageTraceSmoother(3), assign the configured path builder before tracing a local single-frame BMP
//       image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create a placeholder SVG document as required (no loading of existing files)
        using (var placeholder = new SVGDocument())
        {
            // Configure vectorization: limit colors and set a SplinePathBuilder with a smoother of severity 3
            var configuration = new ImageVectorizerConfiguration
            {
                ColorsLimit = 128,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(3)
                }
            };

            // Initialise the vectorizer with the custom configuration
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the local single‑frame BMP image (image.bmp) and obtain an SVG document
            using (SVGDocument document = vectorizer.Vectorize("image.bmp"))
            {
                // Save the resulting SVG
                document.Save("output.svg");
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
