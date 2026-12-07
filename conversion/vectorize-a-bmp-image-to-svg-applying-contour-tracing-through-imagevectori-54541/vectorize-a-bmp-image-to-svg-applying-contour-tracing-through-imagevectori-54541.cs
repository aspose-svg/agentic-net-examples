// Task: Vectorize a BMP image to SVG applying contour tracing through ImageVectorizer and write the SVG
//       file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input BMP image (must exist in the working directory)
        const string inputFile = "image.bmp";
        // Output SVG file
        const string outputFile = "output.svg";

        // Initialize ImageVectorizer with contour tracing configuration
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Use BezierPathBuilder with smoothing and iteration settings
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                }
            }
        };

        // Vectorize the BMP image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
