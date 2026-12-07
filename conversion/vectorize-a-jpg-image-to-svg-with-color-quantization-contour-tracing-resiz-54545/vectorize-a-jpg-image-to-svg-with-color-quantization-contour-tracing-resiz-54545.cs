// Task: Vectorize a JPG image to SVG with color quantization, contour tracing, resizing in ImageVectorizer
//       and store the SVG.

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
        const string outputFile = "image-vectorized.svg";

        // Configure vectorization:
        // - Limit the number of colors (quantization)
        // - Set line width for generated paths
        // - Resize large images before processing
        // - Use a spline path builder with smoothing and simplification (contour tracing)
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 20,               // color quantization
            LineWidth = 1,                  // stroke width of generated paths
            ImageSizeLimit = 500 * 500,     // resize if width*height exceeds this value
            PathBuilder = new SplinePathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(1),
                TraceSimplifier = new ImageTraceSimplifier(0.3f)
            }
        };

        // Create the vectorizer with the above configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the JPG image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
