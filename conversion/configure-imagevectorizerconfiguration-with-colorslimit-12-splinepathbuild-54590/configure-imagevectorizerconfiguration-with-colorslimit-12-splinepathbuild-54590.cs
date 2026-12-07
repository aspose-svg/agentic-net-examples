// Task: Configure ImageVectorizerConfiguration with ColorsLimit = 12, SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), SplinePathBuilder.TraceSmoother = ImageTraceSmoother(3), assign the
//       configured path builder before tracing a local single-frame PNG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source PNG image (single‑frame raster image)
        const string sourceImage = "image.png";

        // Configure vectorization: limit colors, set spline path builder with simplifier and smoother
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 12,
            PathBuilder = new SplinePathBuilder
            {
                TraceSimplifier = new ImageTraceSimplifier(0.3f),
                TraceSmoother   = new ImageTraceSmoother(3)
            }
        };

        // Create the vectorizer with the custom configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the PNG image – the method returns a new SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(sourceImage))
        {
            // Save the resulting SVG
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }

        // Create an empty SVG document as required (not used for vectorization)
        using (var emptyDoc = new SVGDocument())
        {
            // The document is disposed automatically; no further action needed.
        }
    }
}
