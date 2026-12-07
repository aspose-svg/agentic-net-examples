// Task: Configure ImageVectorizerConfiguration with LineWidth = 0.5, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), assign the configured path builder before tracing a local single-frame
//       PNG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create an empty SVG document as required (not used for vectorization)
        using (var emptyDoc = new SVGDocument())
        {
            // Configure vectorization: line width and spline path simplifier
            var configuration = new ImageVectorizerConfiguration
            {
                LineWidth = 0.5f,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.3f)
                }
            };

            // Initialize the vectorizer with the custom configuration
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the local PNG image (single‑frame raster)
            using (SVGDocument vectorizedDoc = vectorizer.Vectorize("image.png"))
            {
                // Save the resulting SVG
                vectorizedDoc.Save("output.svg");
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
