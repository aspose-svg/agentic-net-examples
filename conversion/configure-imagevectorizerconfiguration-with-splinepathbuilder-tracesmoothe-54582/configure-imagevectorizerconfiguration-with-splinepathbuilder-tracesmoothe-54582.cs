// Task: Configure ImageVectorizerConfiguration with SplinePathBuilder.TraceSmoother = ImageTraceSmoother(4),
//       assign the configured path builder before tracing a local single-frame GIF image, vectorize it, and
//       save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input GIF image (single‑frame) and output SVG file names
        const string imagePath = "image.gif";
        const string outputPath = "output.svg";

        // Configure the vectorizer: use SplinePathBuilder with a TraceSmoother severity of 4
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = new SplinePathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(4)
            }
        };

        // Create the vectorizer with the custom configuration
        ImageVectorizer vectorizer = new ImageVectorizer(configuration);

        // Vectorize the GIF image and save the resulting SVG
        using (SVGDocument document = vectorizer.Vectorize(imagePath))
        {
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
