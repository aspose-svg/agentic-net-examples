// Task: Vectorize a JPG image to SVG with color quantization and contour tracing in ImageVectorizer and
//       store the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input JPG file (present in the working directory)
        const string inputFile = "image.jpg";
        // Output SVG file
        const string outputFile = "output.svg";

        // Configure the vectorizer: limit colors and enable contour tracing
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                ColorsLimit = 25,          // color quantization
                LineWidth = 1,
                PathBuilder = new SplinePathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),   // contour smoothing
                    TraceSimplifier = new ImageTraceSimplifier(0.3f) // contour simplification
                }
            }
        };

        // Vectorize the JPG image and save the resulting SVG
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
