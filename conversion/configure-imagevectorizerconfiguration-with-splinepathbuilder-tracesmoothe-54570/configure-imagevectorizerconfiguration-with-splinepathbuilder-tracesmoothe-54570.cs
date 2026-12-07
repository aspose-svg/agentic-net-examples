// Task: Configure ImageVectorizerConfiguration with SplinePathBuilder.TraceSmoother = ImageTraceSmoother(7),
//       assign the configured path builder before tracing a local single-frame BMP image, vectorize it, and
//       save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Path to the local single‑frame BMP image (present in the working directory)
        const string bmpFile = "image.bmp";

        // The document is not used for vectorization but satisfies the "create a new document" rule.
        using (var emptyDoc = new SVGDocument())
        {
            // Configure the vectorizer: use SplinePathBuilder with a TraceSmoother severity of 7.
            var configuration = new ImageVectorizerConfiguration
            {
                PathBuilder = new SplinePathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(7)
                }
            };

            // Initialise the ImageVectorizer with the custom configuration.
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the BMP image; the method returns a new SVGDocument containing the result.
            using (SVGDocument vectorizedDoc = vectorizer.Vectorize(bmpFile))
            {
                // Save the vectorized SVG to the working directory.
                const string outputFile = "output.svg";
                vectorizedDoc.Save(outputFile);
                Console.WriteLine($"Saved {outputFile}");
            }
        }
    }
}
