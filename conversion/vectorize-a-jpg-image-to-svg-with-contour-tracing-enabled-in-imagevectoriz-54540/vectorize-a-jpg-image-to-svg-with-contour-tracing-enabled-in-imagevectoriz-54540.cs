// Task: Vectorize a JPG image to SVG with contour tracing enabled in ImageVectorizer and store the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input JPG image and output SVG file names (relative to the working directory)
        const string inputFile = "image.jpg";
        const string outputFile = "image.svg";

        // Configure the vectorizer with contour tracing (SplinePathBuilder with smoothing)
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                PathBuilder = new SplinePathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(2),
                    TraceSimplifier = new ImageTraceSimplifier(0.1f)
                },
                ColorsLimit = 2,   // limit colors to keep the SVG compact
                LineWidth = 1
            }
        };

        // Vectorize the raster image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
