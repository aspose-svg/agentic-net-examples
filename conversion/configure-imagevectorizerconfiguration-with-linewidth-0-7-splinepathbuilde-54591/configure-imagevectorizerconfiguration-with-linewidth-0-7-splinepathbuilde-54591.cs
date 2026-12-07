// Task: Configure ImageVectorizerConfiguration with LineWidth = 0.7, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), assign the configured path builder before tracing a local single-frame
//       JPG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Path to the source JPG image (single‑frame raster image)
        const string imagePath = "image.jpg";

        // Output SVG file name
        const string outputPath = "output.svg";

        using (var emptyDoc = new SVGDocument())
        {
            // Configure vectorization: set line width and a SplinePathBuilder with a simplifier
            var configuration = new ImageVectorizerConfiguration
            {
                LineWidth = 0.7f,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.3f)
                }
            };

            // Initialise the vectorizer with the custom configuration
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the JPG image – this returns a populated SVGDocument
            using (SVGDocument vectorizedDoc = vectorizer.Vectorize(imagePath))
            {
                // Save the resulting SVG
                vectorizedDoc.Save(outputPath);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
