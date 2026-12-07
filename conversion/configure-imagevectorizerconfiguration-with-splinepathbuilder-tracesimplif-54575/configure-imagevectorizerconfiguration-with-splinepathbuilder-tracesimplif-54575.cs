// Task: Configure ImageVectorizerConfiguration with SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), SplinePathBuilder.TraceSmoother = ImageTraceSmoother(6), assign the
//       configured path builder before tracing a local single-frame GIF image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create a configuration and set a SplinePathBuilder with custom simplifier and smoother
        var configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = new SplinePathBuilder
            {
                TraceSimplifier = new ImageTraceSimplifier(0.3f),
                TraceSmoother   = new ImageTraceSmoother(6)
            }
        };

        // Initialize the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Create an empty SVG document as required (not used for vectorization)
        using (var emptyDoc = new SVGDocument())
        {
            // Vectorize the local single‑frame GIF image
            using (SVGDocument svgDoc = vectorizer.Vectorize("image.gif"))
            {
                // Save the resulting SVG
                svgDoc.Save("output.svg");
                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
