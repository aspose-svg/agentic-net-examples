// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 4, SplinePathBuilder.TraceSmoother =
//       ImageTraceSmoother(3), assign the configured path builder before tracing a local single-frame PNG
//       image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the local single‑frame PNG image (already present in the sandbox)
        const string inputImage = "image.png";
        const string outputSvg = "output.svg";

        // It is not used for vectorization but satisfies the "create a new document" rule.
        using (var emptyDoc = new SVGDocument())
        {
            // Configure the vectorizer: limit colors to 4 and use a SplinePathBuilder
            // with a TraceSmoother of severity 3.
            var pathBuilder = new SplinePathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(3)
            };

            var configuration = new ImageVectorizerConfiguration
            {
                ColorsLimit = 4,
                PathBuilder = pathBuilder
            };

            // Initialize the ImageVectorizer with the custom configuration.
            var vectorizer = new ImageVectorizer(configuration);

            // Vectorize the PNG image; the method returns a new SVGDocument.
            using (SVGDocument document = vectorizer.Vectorize(inputImage))
            {
                // Save the resulting SVG to the working directory.
                document.Save(outputSvg);
                Console.WriteLine($"Saved {outputSvg}");
            }
        }
    }
}
