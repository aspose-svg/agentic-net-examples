// Task: Configure SplinePathBuilder.TraceSimplifier with ImageTraceSimplifier(0.5), vectorize a BMP image,
//       and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Configure the vectorizer to use a SplinePathBuilder with a simplifier tolerance of 0.5
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                PathBuilder = new SplinePathBuilder
                {
                    TraceSimplifier = new ImageTraceSimplifier(0.5f)
                }
            }
        };

        // Vectorize the BMP image (image.bmp) and obtain an SVG document
        using SVGDocument document = vectorizer.Vectorize("image.bmp");

        // Save the resulting SVG to the working directory
        document.Save("output.svg");

        Console.WriteLine("Saved output.svg");
    }
}
