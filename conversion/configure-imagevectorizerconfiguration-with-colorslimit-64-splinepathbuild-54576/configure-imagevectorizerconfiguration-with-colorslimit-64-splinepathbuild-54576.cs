// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 64, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), SplinePathBuilder.TraceSmoother = ImageTraceSmoother(3), assign the
//       configured path builder before tracing a local single-frame TIFF image, vectorize it, and save SVG.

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
            // Configure vectorization settings
            var configuration = new ImageVectorizerConfiguration
            {
                ColorsLimit = 64,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.3f),
                    TraceSmoother = new ImageTraceSmoother(3)
                }
            };

            // Initialize the vectorizer with the configuration
            var vectorizer = new ImageVectorizer
            {
                Configuration = configuration
            };

            // Vectorize the local single‑frame TIFF image
            using (SVGDocument document = vectorizer.Vectorize("image.tiff"))
            {
                // Save the resulting SVG
                document.Save("output.svg");
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
