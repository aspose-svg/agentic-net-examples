// Task: Configure ImageVectorizerConfiguration with SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.4), assign the configured path builder before tracing a local single-frame
//       TIFF image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create an empty SVG document (not used for vectorization, just satisfies the requirement)
        using (var emptyDoc = new SVGDocument())
        {
            // Configure the vectorizer: use SplinePathBuilder with a TraceSimplifier tolerance of 0.4
            var configuration = new ImageVectorizerConfiguration
            {
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.4f)
                }
            };

            // Initialize the vectorizer with the custom configuration
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the local single‑frame TIFF image (image.tiff) and obtain an SVG document
            using (SVGDocument svgDoc = vectorizer.Vectorize("image.tiff"))
            {
                // Save the resulting SVG
                svgDoc.Save("output.svg");
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
