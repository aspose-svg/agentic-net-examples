// Task: Configure ImageVectorizerConfiguration with SplinePathBuilder.TraceSimplifier =
//       ImageTraceSimplifier(0.3), SplinePathBuilder.TraceSmoother = ImageTraceSmoother(3), assign the
//       configured path builder before tracing a local single-frame JPG image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document as required (no existing SVG is loaded)
        using var emptyDoc = new SVGDocument();

        // Prepare the vectorizer configuration with a SplinePathBuilder
        var configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = new SplinePathBuilder
            {
                // Simplify traced paths (0.3 tolerance)
                TraceSimplifier = new ImageTraceSimplifier(0.3f),
                // Smooth traced paths (severity 3)
                TraceSmoother = new ImageTraceSmoother(3)
            }
        };

        // Initialize the vectorizer and assign the configuration
        var vectorizer = new ImageVectorizer
        {
            Configuration = configuration
        };

        // Vectorize a local single‑frame JPG image (image.jpg) and obtain an SVG document
        using SVGDocument vectorizedDoc = vectorizer.Vectorize("image.jpg");

        // Save the resulting SVG
        const string outputFile = "output.svg";
        vectorizedDoc.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
