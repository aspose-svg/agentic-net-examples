// Task: Configure ImageVectorizerConfiguration with LineWidth = 1, SplinePathBuilder.TraceSmoother =
//       ImageTraceSmoother(8), assign the configured path builder before tracing a local single-frame JPG
//       image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source JPG image (single‑frame) and the output SVG file
        const string imagePath = "image.jpg";
        const string outputPath = "output.svg";

        // Configure vectorization: set line width and use a SplinePathBuilder with a smoother of severity 8
        var configuration = new ImageVectorizerConfiguration
        {
            LineWidth = 1,
            PathBuilder = new SplinePathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(8)
            }
        };

        // Create the vectorizer with the prepared configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the raster image and obtain a new SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(imagePath))
        {
            // Save the generated SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
