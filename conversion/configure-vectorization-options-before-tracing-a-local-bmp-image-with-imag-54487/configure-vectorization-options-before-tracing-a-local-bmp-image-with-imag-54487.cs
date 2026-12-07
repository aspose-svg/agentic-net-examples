// Task: Configure vectorization options before tracing a local BMP image with ImageVectorizer and save the
//       resulting document as SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Configure vectorization options
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Limit the number of colors to simplify the SVG
                ColorsLimit = 8,
                // Set the stroke width for generated paths
                LineWidth = 1,
                // Optional background color for the vectorized image
                BackgroundColor = Color.FromRgb(255, 255, 255),
                // Use a spline path builder with smoothing and simplification
                PathBuilder = new SplinePathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(2),
                    TraceSimplifier = new ImageTraceSimplifier(0.1f)
                }
            }
        };

        // Vectorize the local BMP image (image.bmp)
        using (SVGDocument document = vectorizer.Vectorize("image.bmp"))
        {
            // Save the result as a compressed SVGZ file
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
