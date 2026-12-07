// Task: Configure SplinePathBuilder.TraceSimplifier with ImageTraceSimplifier(0.7) before vectorizing a BMP
//       image and save SVG.

// Program.cs
using System;
using Aspose.Svg;                     // SVGDocument
using Aspose.Svg.ImageVectorization; // ImageVectorizer, ImageVectorizerConfiguration, SplinePathBuilder, ImageTraceSimplifier

class Program
{
    static void Main()
    {
        // Configure the vectorizer to use a SplinePathBuilder with a simplifier tolerance of 0.7
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.7f)
                }
            }
        };

        // Vectorize the BMP image (image.bmp must exist in the working directory)
        using var document = vectorizer.Vectorize("image.bmp");

        // Save the resulting SVG document
        document.Save("output.svg");

        Console.WriteLine("Saved output.svg");
    }
}
