// Task: Configure ImageVectorizerConfiguration with SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), assign the configured path builder before tracing a local single-frame
//       ICO image, vectorize it, and save SVG.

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
            // Path to the single‑frame ICO image in the sandbox
            string icoPath = "image.ico";

            // Configure vectorization: use SplinePathBuilder with a TraceSimplifier tolerance of 0.3
            var configuration = new ImageVectorizerConfiguration
            {
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.3f)
                }
            };

            // Create the vectorizer with the custom configuration
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the ICO image – the method returns a new SVGDocument
            using (SVGDocument document = vectorizer.Vectorize(icoPath))
            {
                // Save the resulting SVG
                string outputPath = "output.svg";
                document.Save(outputPath);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
