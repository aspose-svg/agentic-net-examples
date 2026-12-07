// Task: Generate an image stencil from a JPG file with contour tracing enabled and save the SVG stencil.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input raster image (JPG) and output SVG stencil file names
        const string inputPath = "image.jpg";
        const string outputPath = "stencil.svg";

        // Configure the vectorizer with contour tracing (BezierPathBuilder) and stencil effect
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Enable contour tracing via a Bezier path builder
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                ColorsLimit = 10,
                LineWidth = 1,
                // Stencil configuration – mono‑color black stencil
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0)
                }
            }
        };

        // Vectorize the JPG image; the method returns a new SVGDocument
        using SVGDocument document = vectorizer.Vectorize(inputPath);

        // Save the generated SVG stencil
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
