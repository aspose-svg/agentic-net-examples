// Task: Vectorize a TIFF image to SVG using contour tracing option of ImageVectorizer and save the output.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize ImageVectorizer with contour tracing (BezierPathBuilder)
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                }
            }
        };

        // Vectorize the TIFF image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize("image.tiff"))
        {
            // Save the resulting SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
