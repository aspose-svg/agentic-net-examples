// Task: Configure ImageVectorizerConfiguration with LineWidth = 2, assign the configured path builder before
//       tracing a local single-frame GIF image, vectorize it, and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the single‑frame GIF image located in the working directory
        const string imageFile = "image.gif";

        // Output SVG file name
        const string outputFile = "output.svg";

        // Configure vectorization: set line width and assign a path builder
        var configuration = new ImageVectorizerConfiguration
        {
            LineWidth = 2,
            PathBuilder = new BezierPathBuilder()   // default builder; can be customized further if needed
        };

        // Create the vectorizer with the prepared configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the GIF image – this returns an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(imageFile))
        {
            // Save the resulting SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
